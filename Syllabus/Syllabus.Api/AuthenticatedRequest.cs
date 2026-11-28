namespace Syllabus.Api
{
    public abstract class AuthenticatedRequest
    {
        public string SessionId { get; set; }
    }
}
