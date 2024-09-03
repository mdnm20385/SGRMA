namespace SGRMA.Model
{
    public class ImenuItemRol
    {
        public int ImenuItemRolId { get; set; }
        public int ImenuStamp { get; set; }
        public string RolStamp { get; set; }
        public int ImenuItemStamp { get; set; }

        public virtual ImenuItem ImenuItemNavigation { get; set; }
        public virtual Imenu ImenuNavigation { get; set; }
        public virtual Rol RolNavigation { get; set; }
    }
}
