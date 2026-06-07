using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutreachPipeline.Models;

public class EnrichedPerson
{
    public string first_name { get; set; }
    public string last_name { get; set; }
    public string current_job_title { get; set; }

    public EmailInfo email { get; set; }
}
