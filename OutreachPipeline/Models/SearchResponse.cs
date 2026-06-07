using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OutreachPipeline.Models
{
    public class SearchResponse
    {
        public bool error { get; set; }

        public List<SearchResult> results { get; set; }
    }
}
