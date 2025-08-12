using Android.App;
using Android.OS;
using Android.Widget;

namespace AndroidApp1
{
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class MainActivity : Activity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);

            EditText num1 = FindViewById<EditText>(Resource.Id.num1);
            EditText num2 = FindViewById<EditText>(Resource.Id.num2);
            Button btnSumar = FindViewById<Button>(Resource.Id.btnSumar);
            Button btnRestar = FindViewById<Button>(Resource.Id.btnRestar);
            Button btnDividir = FindViewById<Button>(Resource.Id.btnDividir);
            TextView resultado = FindViewById<TextView>(Resource.Id.resultado);


            btnSumar.Click += (sender, e) =>
            {
                if (double.TryParse(num1.Text, out double n1) &&
                    double.TryParse(num2.Text, out double n2))
                {
                    double suma = n1 + n2;
                    resultado.Text = $"Resultado: {suma}";
                }
                else
                {
                    resultado.Text = "Ingresa números válidos";
                }
            };

            btnRestar.Click += (sender, e) =>
            {
                if (double.TryParse(num1.Text, out double n1) &&
                    double.TryParse(num2.Text, out double n2))
                {
                    double resta = n1 - n2;
                    resultado.Text = $"Resultado: {resta}";
                }
                else
                {
                    resultado.Text = "Ingresa números válidos";
                }
            };

            btnDividir.Click += (sender, e) =>
            {
                if (double.TryParse(num1.Text, out double n1) &&
                    double.TryParse(num2.Text, out double n2))
                {
                    double dividir = n1 / n2;
                    resultado.Text = $"Resultado: {dividir}";
                }
                else
                {
                    resultado.Text = "Ingresa números válidos";
                }
            };
        }
    }
}
