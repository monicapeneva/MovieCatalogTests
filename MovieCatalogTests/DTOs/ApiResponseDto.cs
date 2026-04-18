using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalogTests.DTOs
{
    public class ApiResponseDto
    {
        public string Msg { get; set; }
        public MovieDto Movie { get; set; }
    }
}
