using System.Collections.Generic;

namespace SGRMA.DTO
{
    public class DashBoardDto
    {
        public int? TotalVenda { get; set; }
        public string? TotalIngresso { get; set; }
        public int? TotalProducto { get; set; }
        public List<ManceboDto> Mancebo { get; set; }
    }
}
