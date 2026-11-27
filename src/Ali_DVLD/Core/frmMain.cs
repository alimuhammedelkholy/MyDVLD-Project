using Ali_DVLD.Applications.Application_Types;
using Ali_DVLD.Applications.International_License;
using Ali_DVLD.Applications.Local_Driving_License;
using Ali_DVLD.Applications.Renew_Local_License;
using Ali_DVLD.Applications.ReplaceLostOrDamagedLicense;
using Ali_DVLD.Applications.Rlease_Detained_License;
using Ali_DVLD.Drivers;
using Ali_DVLD.Licenses.Detain_License;
using Ali_DVLD.Login;
using Ali_DVLD.Tests.Test_Types;
using Ali_DVLD.User;
using Ali_DVLD_Business;
using DVLD.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ali_DVLD
{
    public partial class frmMain : Form
    {
        private frmLogin _Login;
        public frmMain(frmLogin login)
        {
            InitializeComponent();
            _Login = login;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pMangePeople))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmPeopleList frm = new frmPeopleList();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pMangeUsers))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListUsers frm = new frmListUsers();
            frm.ShowDialog();
        }
        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pMangeDrivers))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListDrivers frm = new frmListDrivers();
            frm.ShowDialog();
        }
        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pAccountSettings))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pAccountSettings))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pAccountSettings))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            clsGlobal.CurrentUser = null;
            _Login.Show();
            this.Close();
        }
        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListApplicationTypes frm = new frmListApplicationTypes();
            frm.ShowDialog();
        }
        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListTestTypes frm = new frmListTestTypes();
            frm.ShowDialog();
        }
        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm.ShowDialog();
        }
        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications();
            frm.ShowDialog();
        }
        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications();
            frm.ShowDialog();
        }
        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }
        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.ShowDialog();
        }
        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
        }
        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }
        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }
        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pApplications))
            {
                MessageBox.Show("Access Denied! please Contact your Admin, on number: [01067566791].", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmListInternationalLicesnseApplications frm = new frmListInternationalLicesnseApplications();
            frm.ShowDialog();
        }
    }
}
