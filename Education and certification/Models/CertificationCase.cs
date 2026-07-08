using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Education_and_certification.Models
{
    public class CertificationTestCase
    {
        [JsonPropertyName("Certificate or Award")]
        public string CertificateName { get; set; }

        [JsonPropertyName("Certified from")]
        public string CertifiedFrom { get; set; }

        [JsonPropertyName("Year")]
        public string Year { get; set; } 
        
        public string scenario { get; set; }

    }

    public class EditCertificationScenario
    {
        public string scenario { get; set; }
        public CertificationTestCase createData { get; set; }
        public CertificationTestCase editData { get; set; }
        public CertificationTestCase editInvalidData { get; set; }
    }
      

    public class CertificationRoot
    {
        public List<CertificationTestCase> CertificationTestCases { get; set; }
    }
}
