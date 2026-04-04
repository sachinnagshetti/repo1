using System;
using System.Threading.Tasks;
using KiteConnect;

namespace KiteConnectSample.Helpers
{
    public class KiteService
    {
        public Kite Kite { get; }
        public Ticker Ticker { get; private set; }

        public KiteService()
        {
            Kite = new Kite(AppConfig.APIKey, Debug: true);
            Kite.SetSessionExpiryHook(OnTokenExpire);
        }

        public async Task InitSessionAsync()
        {
            Console.WriteLine("Goto " + Kite.GetLoginURL());
            Console.WriteLine("Enter request token: ");

            string requestToken = Console.ReadLine();
            User user = Kite.GenerateSession(requestToken, AppConfig.Secret);

            AppConfig.AccessToken = user.AccessToken;
            AppConfig.PublicToken = user.PublicToken;

            Kite.SetAccessToken(AppConfig.AccessToken);
        }

        public void InitTicker()
        {
            Ticker = new Ticker(AppConfig.APIKey, AppConfig.AccessToken);

            Ticker.OnTick += OnTick;
            Ticker.OnReconnect += OnReconnect;
            Ticker.OnNoReconnect += OnNoReconnect;
            Ticker.OnError += OnError;
            Ticker.OnClose += OnClose;
            Ticker.OnConnect += OnConnect;
            Ticker.OnOrderUpdate += OnOrderUpdate;

            Ticker.EnableReconnect(Interval: 5, Retries: 50);
            Ticker.Connect();

            Ticker.Subscribe(Tokens: new UInt32[] { 256265 });
            Ticker.SetMode(Tokens: new UInt32[] { 256265 }, Mode: KiteConnect.Constants.MODE_LTP);
        }

        private static void OnTokenExpire()
        {
            Console.WriteLine("Need to login again");
        }

        private static void OnConnect()
        {
            Console.WriteLine("Connected ticker");
        }

        private static void OnClose()
        {
            Console.WriteLine("Closed ticker");
        }

        private static void OnError(string Message)
        {
            Console.WriteLine("Error: " + Message);
        }

        private static void OnNoReconnect()
        {
            Console.WriteLine("Not reconnecting");
        }

        private static void OnReconnect()
        {
            Console.WriteLine("Reconnecting");
        }

        private static void OnTick(Tick TickData)
        {
            Console.WriteLine("Tick " + Utils.JsonSerialize(TickData));
        }

        private static void OnOrderUpdate(Order OrderData)
        {
            Console.WriteLine("OrderUpdate " + Utils.JsonSerialize(OrderData));
        }
    }
}
