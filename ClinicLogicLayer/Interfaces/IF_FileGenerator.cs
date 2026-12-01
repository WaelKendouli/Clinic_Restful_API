using DTOsLayer.Interfaces;
using DTOsLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicLogicLayer.Interfaces
{
    public interface IF_FileGenerator
    {
        byte[] Generate(clsPrescriptionDataContainer data);
    }
}
