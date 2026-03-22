using System;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace HashImplementation
{
    public partial class Form1 : Form
    {
        private RSA rsaKey;

        public Form1()
        {
            InitializeComponent();
            rsaKey = RSA.Create(2048);
        }

        // 1. SHA-256
        private void btnSHA256_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Please enter a text to process!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(txtInput.Text));
                string hashResult = Convert.ToHexString(bytes).ToLower();

                txtOutput.Text = "=== SHA-256 RESULT ===\r\n";
                txtOutput.Text += $"Hash text:\r\n{hashResult}\r\n\r\n";
                txtOutput.Text += "If you modify a single character the hash output will be different!";
            }
        }

        // 2. HMAC
        private void btnHMAC_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text) || string.IsNullOrWhiteSpace(txtSecretKey.Text))
            {
                MessageBox.Show("You need both text and a secret key for HMAC!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] keyBytes = Encoding.UTF8.GetBytes(txtSecretKey.Text);
            byte[] dataBytes = Encoding.UTF8.GetBytes(txtInput.Text);

            using (HMACSHA256 hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(dataBytes);
                string hmacResult = Convert.ToHexString(hashBytes).ToLower();

                txtOutput.Text = "=== HMAC-SHA256 RESULT ===\r\n";
                txtOutput.Text += $"The HMAC generated based on the secret key is:\r\n{hmacResult}\r\n\r\n";
                txtOutput.Text += "This code guarantees the integrity of the data as well as the fact that it was sent by someone who knows the secret key.";
            }
        }

        // 3. RSA
        private void btnRSA_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Please enter a text to sign!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] dataBytes = Encoding.UTF8.GetBytes(txtInput.Text);

            // Signature generation
            byte[] signature = rsaKey.SignData(dataBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            string signatureBase64 = Convert.ToBase64String(signature);

            // Signature check using the public key
            bool isValid = rsaKey.VerifyData(dataBytes, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

            txtOutput.Text = "=== RSA RESULT ===\r\n";
            txtOutput.Text += "A pair of RSA keys has been used on 2048 bits.\r\n\r\n";
            txtOutput.Text += $"Partially shown generated signature: {signatureBase64.Substring(0, 60)}...\r\n\r\n";

            if (isValid)
            {
                txtOutput.Text += "VERIFICATION STATUS: SUCCES!\r\nThe signature is valid for your text. The integrity and authenticity are confirmed.";
            }
            else
            {
                txtOutput.Text += "VERIFICATION STATUS: FAILED!\r\nThe signature is NOT valid. The data has been modified or does not belong to the right sender.";
            }
        }

        private void txtSecretKey_TextChanged(object sender, EventArgs e)
        {

        }
    }
}