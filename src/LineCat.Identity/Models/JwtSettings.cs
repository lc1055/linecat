namespace LineCat.Identity.Models
{
    public class JwtSettings
    {
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";
        public string Secret { get; set; } = "";
        public long Expires { get; set; }
        public bool ValidateLifetime { get; set; }
    }
}
