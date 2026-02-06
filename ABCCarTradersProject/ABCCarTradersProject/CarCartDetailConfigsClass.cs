using ABCCarTradersProject.CommonCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCCarTradersProject
{
    class CarCartDetailConfigsClass : DBClass
    {

        public CarCartDetails carCartDetails { get; set; }

        public CarCartDetailConfigsClass(CarCartDetails _carCartDetails)
        {
            carCartDetails = _carCartDetails;




        }
    }
}
