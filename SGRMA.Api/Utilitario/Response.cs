namespace SGRMA.Api.Utilitario
{
    public class Response<T>
    {
        public bool Status { get; set; }
        public T Value { get; set; }
        public string Msg { get; set; }
        //public T Datatable { get; set; }
    }
}
