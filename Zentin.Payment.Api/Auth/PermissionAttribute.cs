namespace Zentin.Payment.Api.Auth
{
    /// <summary>
    /// Permission code metadata. No authentication this round (unified enforcement when the gateway is wired up); endpoints carry explicit permission codes for now.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public sealed class PermissionAttribute(string code) : Attribute
    {
        public string Code { get; } = code;
    }
}