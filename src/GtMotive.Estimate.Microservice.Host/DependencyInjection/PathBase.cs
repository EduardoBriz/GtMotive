namespace GtMotive.Estimate.Microservice.Host.DependencyInjection
{
    public class PathBase
    {
        public const string DefaultPathBase = "/";

        public PathBase(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || DefaultPathBase.Equals(value, System.StringComparison.Ordinal))
            {
                this.IsDefault = true;
                this.CurrentWithoutTrailingSlash = DefaultPathBase;
            }
            else
            {
                this.IsDefault = false;
                this.CurrentWithoutTrailingSlash = value.TrimEnd('*').TrimEnd('/');
            }
        }

        public bool IsDefault { get; }

        public string CurrentWithoutTrailingSlash { get; }
    }
}
