using AutoMapper;
using ModernIT_WEPAPI_Task.Core.Entities;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ModernIT_WEPAPI_Task.Core.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Applicant, ApplicantDto>();
            CreateMap<CreateApplicantDto, Applicant>();
            CreateMap<UpdateApplicantDto, Applicant>();
        }
    }
}
