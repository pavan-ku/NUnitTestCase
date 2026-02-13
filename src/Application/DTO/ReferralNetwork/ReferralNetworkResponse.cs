namespace Naava.Application.DTO.ReferralNetwork
{
    public record ReferralNetworkResponse
    {
        public string Name { get; set; }
        public int TotalReferrals { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime? LastRegistration { get; set; }
    }
}
