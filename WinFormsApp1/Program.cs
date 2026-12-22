using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// ТОЧКА ВХОДА В ПРИЛОЖЕНИЕ
        /// 
        /// ИНСТРУКЦИЯ: Как добавить новый метод оплаты (например, криптовалюту)?
        /// 1. В файле Patterns.cs создайте класс CryptoPayment : IPaymentStrategy.
        /// 2. Реализуйте ProcessPayment().
        /// 3. В MainForm.cs добавьте "Криптовалюта" в cmbPayment.Items.
        /// 4. В обработчике btnPay.Click добавьте case 4: _orderStrategy.SetPaymentStrategy(new CryptoPayment()).
        /// 
        /// Паттерн Strategy позволяет добавить новый метод, не меняя класс OrderStrategy.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize(); // или Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}