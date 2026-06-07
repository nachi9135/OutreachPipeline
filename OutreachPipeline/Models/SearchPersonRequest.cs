using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutreachPipeline.Models;

public class SearchPersonRequest
{
    public int Page { get; set; }

    public object Filters { get; set; }
}