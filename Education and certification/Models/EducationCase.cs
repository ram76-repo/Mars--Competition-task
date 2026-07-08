using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_and_certification.Models
{
    public class EducationTestCase
    {
        public string UniversityName { get; set; } 
        public string Country { get; set; }
        public string Title { get; set; } 
        public string Degree { get; set; } 
        public string GraduationYear { get; set; }

        public string scenario { get; set; }

    }

    public class EditEducationScenario
    {
        public string scenario { get; set; }
        public EducationTestCase createData { get; set; }
        public EducationTestCase editData { get; set; }

        public EducationTestCase editInvalidData { get; set; }
    }
      

    public class EducationRoot
    {
        public List<EducationTestCase> EducationTestCases { get; set; }
    }
}
