using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdminCylsys.Models;

namespace AdminCylsys.Interface
{
    internal interface IMagazine
    {
        ResponseModel addTittleMagazine(MagazineModel model);
        ResponseModel UnsubscribeMagazine(int id);
        List<MagazineModel> GetActiveMagazines();
    }
}
