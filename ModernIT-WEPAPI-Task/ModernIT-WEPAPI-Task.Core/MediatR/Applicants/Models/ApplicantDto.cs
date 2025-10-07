using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Models
{
    public class ApplicantDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string CountryOfOrigin { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool Hired { get; set; }
    }

    public class CreateApplicantDto
    {
        public string Name { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string CountryOfOrigin { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool Hired { get; set; }
    }

    public class UpdateApplicantDto
    {
        public string Name { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string CountryOfOrigin { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool Hired { get; set; }
    }
}
