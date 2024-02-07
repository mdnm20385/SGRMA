namespace SGRMA.Model
{
    public partial class ImenuItem
    {
        public int ImenuItemStamp { get; set; }
        public string Text { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string? RouterLink { get; set; }
        public int? ImenuStamp { get; set; }

        public virtual Imenu? ImenuStampNavigation { get; set; }
    }
}
