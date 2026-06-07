using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutreachPipeline.Models;

public class Person
{
    public string person_id { get; set; }

    public string first_name { get; set; }

    public string last_name { get; set; }

    public string current_job_title { get; set; }

    public string linkedin_url { get; set; }
}