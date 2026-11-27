using Ali_DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ali_DVLD_Business
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;
        public enum enPermissions { eAll = -1, None = 0, pApplications = 1, pMangePeople = 2, pMangeDrivers = 4, pMangeUsers = 8, pAccountSettings = 16 };
        public int UserID {  get; set; }
        public int PersonID { get; set; }
        public clsPerson PersonInfo;
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public int Permissions { get; set; }
        public clsUser()
        {
            UserID = -1;
            UserName = "";
            Password = "";
            IsActive = true;
            Permissions = -1;
            Mode = enMode.AddNew;
        }
        private clsUser(int UserID,int PersonID,string UserName,string Password,bool IsActive,int Permissions)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Permissions = Permissions;
            Mode = enMode.Update;
        }
        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive, this.Permissions);

            return (this.UserID != -1);
        }
        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive, this.Permissions);
        }
        public static clsUser FindByUserID(int UserID)
        {
            string UserName = "", Password = "";
            bool IsActive = false;
            int PersonID = -1, Permissions = -1;

            if (clsUserData.GetUserInfoByUserID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive, ref Permissions))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive, Permissions);
            else
                return null;
        }
        public static clsUser FindByUserName(string UserName)
        {
            string Password = "";
            bool IsActive = false;
            int PersonID = -1, Permissions = -1, UserID = -1;

            if (clsUserData.GetUserInfoByUserName(UserName, ref UserID, ref PersonID, ref Password, ref IsActive, ref Permissions))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive, Permissions);
            else
                return null;
        }
        public static clsUser FindByPersonID(int PersonID)
        {
            string UserName = "", Password = "";
            bool IsActive = false;
            int UserID = -1, Permissions = -1;

            if (clsUserData.GetUserInfoByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive, ref Permissions))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive, Permissions);
            else
                return null;
        }
        public static clsUser FindByUserNameAndPassword(string UserName, string Password)
        {
            bool IsActive = false;
            int UserID = -1, Permissions = -1, PersonID = -1;

            if(clsUserData.GetUserInfoByUserNameAndPassword(UserName,Password,ref UserID,ref PersonID,ref IsActive,ref Permissions))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive, Permissions);
            else
                return null;
        }
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }
        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }
        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }
        public static bool IsUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }
        public static bool IsUserExistByPersonID(int PersonID)
        {
            return clsUserData.IsUserExistByPersonID(PersonID);
        }
        public bool CheckAccessPermission(enPermissions permission)
        {
            if(this.Permissions == (int)enPermissions.eAll)
                return true;

            if ((permission & (enPermissions)this.Permissions) == permission)
                return true;
            else
                return false;
        }
    }
}
