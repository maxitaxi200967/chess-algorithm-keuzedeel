using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Schaakspel
{
    public class PgnDialoog : Form
    {
        private readonly string _pgn;
        private readonly Label _lblMelding;

        public PgnDialoog(string titel, string samenvatting, string pgn)
        {
            _pgn = pgn;

            Text = titel;
            ClientSize = new Size(520, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.WhiteSmoke;

            var lblSamenvatting = new Label
            {
                Location = new Point(16, 14),
                Size = new Size(488, 24),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Text = samenvatting
            };

            var txtPgn = new TextBox
            {
                Location = new Point(16, 44),
                Size = new Size(488, 266),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9.5F),
                BackColor = Color.White,
                Text = pgn
            };

            _lblMelding = new Label
            {
                Location = new Point(16, 316),
                Size = new Size(488, 18),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.DarkGreen,
                Text = "Plak deze PGN in Lichess, Chess.com of een andere schaakanalyse."
            };

            var btnKopieer = new Button
            {
                Location = new Point(16, 338),
                Size = new Size(140, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Text = "Kopieer PGN"
            };
            btnKopieer.Click += BtnKopieer_Click;

            var btnOpslaan = new Button
            {
                Location = new Point(164, 338),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 9F),
                Text = "Opslaan als .pgn..."
            };
            btnOpslaan.Click += BtnOpslaan_Click;

            var btnSluiten = new Button
            {
                Location = new Point(404, 338),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 9F),
                Text = "Sluiten",
                DialogResult = DialogResult.OK
            };

            AcceptButton = btnSluiten;
            CancelButton = btnSluiten;

            Controls.Add(lblSamenvatting);
            Controls.Add(txtPgn);
            Controls.Add(_lblMelding);
            Controls.Add(btnKopieer);
            Controls.Add(btnOpslaan);
            Controls.Add(btnSluiten);
        }

        private void BtnKopieer_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(_pgn);
            _lblMelding.Text = "PGN gekopieerd naar het klembord!";
        }

        private void BtnOpslaan_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PGN-bestand (*.pgn)|*.pgn|Alle bestanden (*.*)|*.*";
                sfd.FileName = $"schaakpartij_{DateTime.Now:yyyyMMdd_HHmm}.pgn";
                sfd.DefaultExt = "pgn";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, _pgn, new UTF8Encoding(false));
                    _lblMelding.Text = $"Opgeslagen als {Path.GetFileName(sfd.FileName)}";
                }
            }
        }
    }
}

