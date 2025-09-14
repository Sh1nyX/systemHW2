namespace WinFormsApp1
{
	public partial class Form1 : Form
	{

		private Thread thread;
		private bool isRunning = false;
		public Form1()
		{
			InitializeComponent();
		}

		private void txtLower_Click(object sender, EventArgs e) //це всьо я нагенерував на провсяк випадок але не згодилося((( 
		{

		}

		private void txtUpper_Click(object sender, EventArgs e)
		{

		}

		private void startButton_Click(object sender, EventArgs e)
		{
			if (isRunning) return;

			int lower = 2;
			int upper = int.MaxValue;

			if (!string.IsNullOrWhiteSpace(txtLower.Text) && int.TryParse(txtLower.Text, out int l)) //це перетворення рядка у число крч 
				lower = Math.Max(l, 2);
			if (!string.IsNullOrWhiteSpace(txtUpper.Text) && int.TryParse(txtUpper.Text, out int u))
				upper = u;

			isRunning = true;
			thread = new Thread(() => GeneratePrimes(lower, upper));
			thread.IsBackground = true;
			thread.Start();
		}

		private void stopButton_Click(object sender, EventArgs e)
		{
			isRunning = false;
		}

		private void output_Click(object sender, EventArgs e)
		{

		}

		private void GeneratePrimes(int lower, int upper) //
		{
			for (int i = lower; i <= upper && isRunning; i++) //тут карочє ще перевірка чи не вийшов користувач з програми отакі діла
			{
				if (isPrime(i))
				{

					Invoke((MethodInvoker)(() =>
					{
						output.Text = i.ToString();
					})); //цю конструкцію я злизав з інтернету, але ж працює._.
					Thread.Sleep(1000);
				}
			}



		}
		public bool isPrime(int num) //перевіряє на число на чи є воно простим
		{
			if (num < 2) return false;
			for (int i = 2; i * i <= num; i++) 
			{
				if (num % i == 0) return false;
			}
			return true;
		}
	}
}
