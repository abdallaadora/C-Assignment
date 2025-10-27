using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.MemberViewModel
{
    public class HealthRecordViewModel
    {
        #region Height
        [Required(ErrorMessage = "Height Is Required")]
        [Range(0.1, 300, ErrorMessage = "Height Must Be Between 0.1 And 300")]
        public decimal Height { get; set; }

        #endregion

        #region Weight
        [Required(ErrorMessage = "Height Is Required")]
        [Range(0.1, 500, ErrorMessage = "Weight Must Be Between 0.1 And 500")]
        public decimal Weight { get; set; }
        #endregion

        #region BloodType
        [Required(ErrorMessage = "Height Is Required")]
        [StringLength(3, ErrorMessage = "BloodType Must Be Between 3 Char or 1 Less")]

        public string BloodType { get; set; } = null!; 
        #endregion

        public string?  Note { get; set; }
    }
}
