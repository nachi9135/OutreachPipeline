using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutreachPipeline.Models;

public class EnrichResponse
{
    public bool error { get; set; }

    public EnrichedPerson person { get; set; }
}