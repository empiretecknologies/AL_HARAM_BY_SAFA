namespace Empire_ERP.Models
{
    public class AboutUsContent
    {
        public string HeroKicker { get; set; } = "";
        public string HeroTitle { get; set; } = "";
        public string HeroTagline { get; set; } = "";
        public List<string> Chips { get; set; } = new();

        public string WhoWeAreTitle { get; set; } = "";
        public string WhoWeAreParagraph1 { get; set; } = "";
        public string WhoWeAreParagraph2 { get; set; } = "";

        public string ServicesTitle { get; set; } = "";
        public List<AboutUsServiceItem> Services { get; set; } = new();

        public string ContactTitle { get; set; } = "";
        public string AddressLabel { get; set; } = "";
        public string Address { get; set; } = "";
        public string PhoneLabel { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Phone2Label { get; set; } = "";
        public string Phone2 { get; set; } = "";
        public string WebsiteLabel { get; set; } = "";
        public string WebsiteUrl { get; set; } = "";
        public string WebsiteText { get; set; } = "";
    }

    public class AboutUsServiceItem
    {
        public string Title { get; set; } = "";
        public string Icon { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
