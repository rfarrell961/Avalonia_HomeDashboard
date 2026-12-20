using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using HomeDashboard.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HomeDashboard.Models.Contexts
{
    public class CalendarContext
    {
        public static string CALENDAR_CREDENTIALS_FILE = "credentials.json";

        private readonly EnvironmentVariables _environment;

        public CalendarContext(EnvironmentVariables env)
        {
            _environment = env;
        }

        public async Task LoadCalendarData(CancellationToken cancellationToken)
        {
            string[] scopes = { CalendarService.Scope.CalendarReadonly };

            UserCredential credential;
            using (FileStream stream = new FileStream(CALENDAR_CREDENTIALS_FILE, FileMode.Open, FileAccess.Read))
            {
                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    scopes,
                    "user",
                    cancellationToken,
                    new FileDataStore("token.json", true));
            }

            CalendarService service = new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = MainViewModel.APPLICATION_NAME
            });

            Calendar calendar = service.Calendars.Get(_environment.CalendarId).Execute();
        }
    }
}
