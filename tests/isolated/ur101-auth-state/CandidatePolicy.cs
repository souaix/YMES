namespace Ur101AuthState;

// Isolated proposal only: no connection to YMES, no production registration.
public static class CandidatePolicy
{
    public static bool IsActive(int? issueState) => issueState == 2;
}
