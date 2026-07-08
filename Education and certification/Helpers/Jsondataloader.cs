using Education_and_certification.Models;
using Education_and_certification.Pages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Education_and_certification.Helpers
{
    public static class Jsondataloader
    {
        public static Dictionary<string, List<EducationTestCase>> LoadJson(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<Dictionary<string, List<EducationTestCase>>>(json, options);
            if (result == null)
            {
                throw new JsonException("Failed to deserialize education test data");
            }
            return result;
        }

        public static Dictionary<string, List<CertificationTestCase>> LoadCertificationjson(string filePath)
        {
            var Certificationjson = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<Dictionary<string, List<CertificationTestCase>>>(Certificationjson, options);
            if (result == null)
            {
                throw new JsonException("Failed to deserialize certification test data");
            }
            return result;
        }


    }
}

