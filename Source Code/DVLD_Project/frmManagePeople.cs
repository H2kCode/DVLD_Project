using DVLD_BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmManagePeople : Form
    {
        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void _FillCountriesInComboBox()
        {
            cbCountries.DataSource = clsCountries_BLL.GetAllCountries();
            cbCountries.DisplayMember = "CountryName";
            cbCountries.ValueMember = "CountryName";
            cbCountries.SelectedValue = "Oman";
        }
         private void _UpdateRecordsCount()
        {
            lblRecordsValue.Text = dgvPeopleInfo.Rows.Count.ToString();
        }
        private void _RefreshPeopleList()
        {
            dgvPeopleInfo.DataSource = clsPeople_BLL.GetAllPeopleInfo();
            _UpdateRecordsCount();
            dgvPeopleInfo.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 12F);
            dgvPeopleInfo.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);

        }
        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            _RefreshPeopleList();
            _FillCountriesInComboBox();
            _FilterSettings(0);
        }

        private void _FilterSettings(int SelectedIndex)
        {

            switch (SelectedIndex)
            {
                case 0:
                    txtFilter.Visible = false;
                    txtFilter.Clear(); 
                    break;
                default:
                    if (SelectedIndex > 0) 
                    {    
                        txtFilter.Visible = true;
                        txtFilter.Clear();
                        txtFilter.Focus();
                    }
                    break;

            }
        }


        private string _GetFilterColumnName(int SelectedIndex)
        {
            switch (SelectedIndex)
            {
                case 1: return "PersonID";
                case 2: return "NationalNo";
                case 3: return "FirstName";
                case 4: return "SecondName";
                case 5: return "ThirdName";
                case 6: return "LastName";
                case 7: return "Nationality";
                case 8: return "Gendor";
                case 9: return "Phone";
                case 10: return "Email";
                default: return string.Empty;
            }
        }
        private void _FilterResult()
        {

            DataTable dt = dgvPeopleInfo.DataSource as DataTable;

            if (dt == null) return;

            string FilterColumn = _GetFilterColumnName(cbFilter.SelectedIndex);
            string FilterValue = txtFilter.Text.Trim();

    
            
            if (String.IsNullOrWhiteSpace(FilterValue) || string.IsNullOrWhiteSpace(FilterColumn))
            {
                dt.DefaultView.RowFilter = string.Empty;
                _UpdateRecordsCount();
                return;
            }
            else if(FilterColumn == "PersonID")
            {
                if(int.TryParse(FilterValue,out int Result))
                {
                    dt.DefaultView.RowFilter = $"[{FilterColumn}] = {Result}";
                }
                else
                {
                    dt.DefaultView.RowFilter = String.Empty;
                }
            }


            else
            {
                FilterValue = FilterValue.Replace("'", "''");
                dt.DefaultView.RowFilter = $"[{FilterColumn}] LIKE '{FilterValue}%'";
            }

            _UpdateRecordsCount();

        }


        
        private void dgvPeopleInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterSettings(cbFilter.SelectedIndex);
            
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            _FilterResult();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            int index = cbFilter.SelectedIndex;

         
            if (index == 1 || index == 9)
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
                return;
            }

         
            if (index >= 3 && index <= 8)
            {
                if (char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
      
    }
}
