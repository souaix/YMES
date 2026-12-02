using System.Security.Claims;

namespace IsolatedAuthorization;

// These identifiers describe synthetic endpoint cases only, not verified MES FunctionNo mappings.
public enum Endpoint { CarrierCategoryRead=1, ApprovedAccessoryOptions=2, RecipeBasisRead=3 }
public enum Operation { Read=1 }
public enum Outcome { AllowFull, AllowScoped, Deny, Unavailable }
public enum FactKind { Full=1, Scoped=2, Deny=3, Unavailable=4 }
// Fixture-only dimension; production dimensions and their query enforcement are not established.
public enum ScopeDimension { ExampleUnit=1 }

public sealed record AccessRequest(Endpoint Endpoint, Operation Operation);
public sealed record ScopeFact(ScopeDimension Dimension, IReadOnlyList<string>? Values);
public sealed record PermissionFact(FactKind Kind, ScopeFact? Scope=null);
public sealed record AccessDecision(Outcome Outcome, ScopeDimension? Dimension=null, IReadOnlyList<string>? Values=null);

// Implementations are trusted server dependencies. They must derive authorization from server-side
// evidence; no raw HTTP actor, client scopes, or client SQL are accepted by this interface.
public interface IPermissionFacts { Task<PermissionFact?> ResolveAsync(string actor,AccessRequest endpoint,CancellationToken cancellationToken); }

public static class AuthorizationDecision
{
    public static async Task<AccessDecision> DecideAsync(ClaimsPrincipal? principal,AccessRequest? request,IPermissionFacts? facts,CancellationToken ct=default)
    {
        var identities=principal?.Identities.Where(i=>i.IsAuthenticated).ToArray() ?? [];
        if (identities.Length!=1) return new(Outcome.Deny);
        var claims=identities[0].FindAll(ClaimTypes.NameIdentifier).Select(c=>c.Value).ToArray();
        if(claims.Length!=1 || !ValidText(claims[0],128) || string.IsNullOrWhiteSpace(claims[0])) return new(Outcome.Deny);
        if(request is null || !Enum.IsDefined(request.Endpoint) || request.Operation!=Operation.Read || facts is null) return new(Outcome.Unavailable);
        try {
            ct.ThrowIfCancellationRequested();
            var fact=await facts.ResolveAsync(claims[0],request,ct);
            ct.ThrowIfCancellationRequested();
            if(fact is null)return new(Outcome.Unavailable);
            if(fact.Kind==FactKind.Deny && fact.Scope is null)return new(Outcome.Deny);
            if(fact.Kind==FactKind.Unavailable && fact.Scope is null)return new(Outcome.Unavailable);
            if(fact.Kind==FactKind.Full && fact.Scope is null)return new(Outcome.AllowFull);
            if(fact.Kind!=FactKind.Scoped || fact.Scope is null || !Enum.IsDefined(fact.Scope.Dimension) || fact.Scope.Values is null)
                return new(Outcome.Unavailable);
            var values=fact.Scope.Values.Take(1001).ToArray();
            if(values.Length is 0 or >1000 || values.Any(v=>!ValidText(v,128)||string.IsNullOrWhiteSpace(v)) || values.Distinct(StringComparer.Ordinal).Count()!=values.Length)
                return new(Outcome.Unavailable);
            return new(Outcome.AllowScoped,fact.Scope.Dimension,Array.AsReadOnly(values));
        } catch(OperationCanceledException) when(ct.IsCancellationRequested) { throw; } catch { return new(Outcome.Unavailable); }
    }
    private static bool ValidText(string? value,int maximum){
        if(value is null || value.Length>maximum)return false;
        for(var i=0;i<value.Length;i++){
            if(value[i]=='\0')return false;
            if(char.IsHighSurrogate(value[i])){if(++i>=value.Length||!char.IsLowSurrogate(value[i]))return false;}
            else if(char.IsLowSurrogate(value[i]))return false;
        }
        return true;
    }
}
