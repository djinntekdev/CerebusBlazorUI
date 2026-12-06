using CerebusBlazorUI.Classes.User;
using CerebusBlazorUI.Utilities.Entity;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.Extensions.Configuration;

namespace CerebusBlazorUI.Utilities.Session
{
    public static class Session
    {
        [Inject]
        private static ProtectedSessionStorage? Storage { get; set; }

        [Inject]
        private static CerebusContext? Context { get; set;  }

        [Inject]
        private static ApplicationAccessTokenManager? TokenManager { get; set; }

        [Inject]
        private static IConfiguration? Configuration { get; set; }

        #region Properties

        //public UserSession SessionData { get; set; }


        #endregion

        #region Constructors



        #endregion

        #region Methods

        public static async Task StartSession(User user)
        {
            try
            {
                UserSession SessionData = new UserSession(user);
                SessionData.SessionStartTime = DateTime.UtcNow;
                SessionData.LastActivity = DateTime.UtcNow;
                //SessionData.SessionExpiration = DateTime.UtcNow.AddMinutes(30d);
                SessionData.SessionExpiration = DateTime.UtcNow.AddMinutes(Double.Parse(Configuration["AppSettings:Session:Countdown"])); //  Configuration["Logging:LogLevel:Default"];
                SessionData.IsSessionActive = true;
                SessionData.CanExtend = true;

                //TokenManager.

                await Storage.SetAsync("session", SessionData);
            }
            catch (Exception ex) 
            { 
            
            }
        }

        public static async Task ExtendSession(int minutes)
        {
            try
            {
                UserSession SessionData = await GetSessionData();
                SessionData.SessionExpiration = DateTime.UtcNow.AddMinutes(minutes);
                await Storage.SetAsync("session", SessionData);

            }
            catch (Exception ex)
            {

            }
        }

        public static async Task CloseSession()
        {
            try
            {
                await Storage.DeleteAsync("session");
                //TODO: redirect to login?
            }
            catch (Exception ex)
            {

            }
        }

        public static bool IsSessionValid()
        {
            return true;
        }

        public static async Task<User> GetCurrentUser()
        {
            ProtectedBrowserStorageResult<UserSession> data = new ProtectedBrowserStorageResult<UserSession>();
            User user;

            data = await Storage.GetAsync<UserSession>("session");

            if (!data.Success)
            {
                throw new Exception("Session Data is null");
            }

            int id = data.Value.UserID;
            user = Context.Users.Where(u => u.ID == id).FirstOrDefault();
            return user;
        }

        public static async Task<UserSession> GetSessionData()
        {
            ProtectedBrowserStorageResult<UserSession> data = new ProtectedBrowserStorageResult<UserSession>();

            data = await Storage.GetAsync<UserSession>("session");

            if (!data.Success)
            {
                throw new Exception("Session Data is null");
            }

            return data.Value;
        }

        //public static async Task ShowSessionExpirationMessageBoxAsync()
        //{
        //    var dialog = await DialogService.ShowMessageBoxAsync(new DialogParameters<MessageBoxContent>()
        //    {
        //        Content = new()
        //        {
        //            Title = "My title",
        //            MarkupMessage = new MarkupString("My <strong>customized</strong> message"),
        //            Icon = new Icons.Regular.Size24.Games(),
        //            IconColor = Color.Success,
        //        },
        //        PrimaryAction = "Plus",
        //        SecondaryAction = "Minus",
        //        Width = "300px",
        //    });
        //    var result = await dialog.Result;
        //    canceled = result.Cancelled;
        //}

        //public List<UserRole> GetCurrentUserRoles()
        //{
        //    return Roles;
        //}

        #endregion
    }
}
