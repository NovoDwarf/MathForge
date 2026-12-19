using System.Text;
using MathForge.Cryptography.Classical.Monoalphabetic;

namespace MathForge.Maui.Views.Modules;

public partial class CryptographyPage : ContentPage
{
	public CryptographyPage()
	{
		InitializeComponent();
	}

	public string Route => "Algorithms/Cryptography";

	private void OnEncryptClicked(object sender, EventArgs e)
	{
		if (!TryGetCipher(out var cipher))
			return;

		var source = Encoding.UTF8.GetBytes(PlainText.Text ?? string.Empty);
		var result = new byte[source.Length];
		cipher.Encrypt(source, result);
		CipherText.Text = Convert.ToBase64String(result);
		Message.Text = string.Empty;
	}

	private void OnDecryptClicked(object sender, EventArgs e)
	{
		if (!TryGetCipher(out var cipher))
			return;

		try
		{
			var source = Convert.FromBase64String(CipherText.Text ?? string.Empty);
			var result = new byte[source.Length];
			cipher.Decrypt(source, result);
			PlainText.Text = new UTF8Encoding(false, true).GetString(result);
			Message.Text = string.Empty;
		}
		catch (Exception exception) when (exception is FormatException or DecoderFallbackException)
		{
			Message.Text = "Проверьте Base64 и значение сдвига.";
		}
	}

	private bool TryGetCipher(out CaesarCipher cipher)
	{
		if (!byte.TryParse(Shift.Text, out var shift))
		{
			Message.Text = "Введите целый сдвиг от 0 до 255.";
			cipher = null!;
			return false;
		}

		cipher = new CaesarCipher(shift);
		return true;
	}
}