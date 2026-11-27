using Ali_DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ali_DVLD.User.Controlls
{
    public partial class ctrlusersCard : UserControl
    {
        private clsUser _User;
        private int _UserID = -1;

        public int UserID
        {
            get { return _UserID; }
        }
        public ctrlusersCard()
        {
            InitializeComponent();
        }
        private void _ResetPersonInfo()
        {
            ctrlPersonCard1.ResetPersonInfo();
            lblID.Text = "[???]";
            lblUName.Text = "[???]";
            lblActive.Text = "[???]";
            lblPermission.Text = "[???]";
        }
        private void _FillUserInfo()
        {
            ctrlPersonCard2.LoadPersonInfo(_User.PersonID);
            lblID.Text = _User.UserID.ToString();
            lblUName.Text = _User.UserName.ToString();

            if (_User.IsActive)
                lblActive.Text = "Yes";
            else
                lblActive.Text = "No";

            lblPermission.Text = _User.Permissions.ToString();
        }
        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;
            _User = clsUser.FindByUserID(UserID);
            if (_User == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No User with UserID = " + UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillUserInfo();
        }
    }
}
