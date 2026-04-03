namespace GestionnaireLivresWinForms
{
    using Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows.Forms;

    public class MainForm : Form
    {
        private List<Livre> livres = new();
        
        // Déclaration des contrôles
        private TextBox? txtTitre;
        private TextBox? txtAuteur;
        private TextBox? txtAnnee;
        private ComboBox? cmbGenre;
        private CheckBox? chkLu;
        private DataGridView? dgvLivres;
        private Button? btnAjouter;
        private Button? btnModifier;
        private Button? btnSupprimer;

        public MainForm()
        {
            InitializeFormByCode();
            ChargerLivresParDefaut();
        }

        private void InitializeFormByCode()
        {
            // Configuration de la fenêtre
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.Text = "Gestionnaire de Livres - WinForms";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            // Création du TableLayoutPanel principal
            TableLayoutPanel mainLayout = new();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 2;
            mainLayout.RowCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

            // --- PANNEAU GAUCHE (Formulaire) ---
            Panel formPanel = new();
            formPanel.Dock = DockStyle.Fill;
            formPanel.Padding = new Padding(15);
            formPanel.AutoScroll = true;
            formPanel.BackColor = System.Drawing.SystemColors.Window;
            
            int yPos = 10;
            int labelWidth = 250;

            Label titleLabel = new() { Text = "Titre:", Location = new System.Drawing.Point(10, yPos), AutoSize = true };
            yPos += 25;
            txtTitre = new() { Location = new System.Drawing.Point(10, yPos), Width = labelWidth, Height = 30 };
            yPos += 40;

            Label authorLabel = new() { Text = "Auteur:", Location = new System.Drawing.Point(10, yPos), AutoSize = true };
            yPos += 25;
            txtAuteur = new() { Location = new System.Drawing.Point(10, yPos), Width = labelWidth, Height = 30 };
            yPos += 40;

            Label yearLabel = new() { Text = "Année:", Location = new System.Drawing.Point(10, yPos), AutoSize = true };
            yPos += 25;
            txtAnnee = new() { Location = new System.Drawing.Point(10, yPos), Width = labelWidth, Height = 30 };
            yPos += 40;

            Label genreLabel = new() { Text = "Genre:", Location = new System.Drawing.Point(10, yPos), AutoSize = true };
            yPos += 25;
            cmbGenre = new()
            {
                Location = new System.Drawing.Point(10, yPos),
                Width = labelWidth,
                Height = 30,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGenre.Items.AddRange(new[] { "Roman", "SF", "Fantasy", "Policier", "Autre" });
            yPos += 40;

            chkLu = new()
            {
                Text = "Lu ?",
                Location = new System.Drawing.Point(10, yPos),
                AutoSize = true
            };
            yPos += 40;

            btnAjouter = new() { Text = "Ajouter", Location = new System.Drawing.Point(10, yPos), Width = 110, Height = 40 };
            btnModifier = new() { Text = "Modifier", Location = new System.Drawing.Point(130, yPos), Width = 110, Height = 40 };
            yPos += 50;
            btnSupprimer = new() { Text = "Supprimer", Location = new System.Drawing.Point(10, yPos), Width = labelWidth, Height = 40, ForeColor = System.Drawing.Color.Red };

            // Ajouter les contrôles au formulaire
            formPanel.Controls.Add(titleLabel);
            formPanel.Controls.Add(txtTitre);
            formPanel.Controls.Add(authorLabel);
            formPanel.Controls.Add(txtAuteur);
            formPanel.Controls.Add(yearLabel);
            formPanel.Controls.Add(txtAnnee);
            formPanel.Controls.Add(genreLabel);
            formPanel.Controls.Add(cmbGenre);
            formPanel.Controls.Add(chkLu);
            formPanel.Controls.Add(btnAjouter);
            formPanel.Controls.Add(btnModifier);
            formPanel.Controls.Add(btnSupprimer);

            // --- PANNEAU DROIT (Liste) ---
            Panel listPanel = new();
            listPanel.Dock = DockStyle.Fill;
            listPanel.Padding = new Padding(15);
            listPanel.BackColor = System.Drawing.SystemColors.Window;

            Label listLabel = new() { Text = "Livres:", Location = new System.Drawing.Point(10, 10), AutoSize = true };
            dgvLivres = new()
            {
                Location = new System.Drawing.Point(10, 35),
                Size = new System.Drawing.Size(480, 600),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                Dock = DockStyle.Fill
            };
            dgvLivres.Columns.Add("Titre", "Titre");
            dgvLivres.Columns.Add("Auteur", "Auteur");
            dgvLivres.Columns.Add("Annee", "Année");
            dgvLivres.Columns.Add("Genre", "Genre");
            dgvLivres.Columns.Add("Lu", "Lu");
            
            // Ajuster les largeurs des colonnes
            dgvLivres.Columns[0].Width = 100;
            dgvLivres.Columns[1].Width = 80;
            dgvLivres.Columns[2].Width = 70;
            dgvLivres.Columns[3].Width = 80;
            dgvLivres.Columns[4].Width = 40;

            listPanel.Controls.Add(listLabel);
            listPanel.Controls.Add(dgvLivres);

            mainLayout.Controls.Add(formPanel, 0, 0);
            mainLayout.Controls.Add(listPanel, 1, 0);

            this.Controls.Add(mainLayout);

            // Ajouter les événements
            btnAjouter.Click += (s, e) => AjouterLivre();
            btnModifier.Click += (s, e) => ModifierLivre();
            btnSupprimer.Click += (s, e) => SupprimerLivre();
            dgvLivres.DoubleClick += (s, e) => ChargerLivreSelection();
            this.Shown += (s, e) => RefreshLivresList();
        }

        private void ChargerLivresParDefaut()
        {
            livres.Add(new Livre { Titre = "Le Seigneur des Anneaux", Auteur = "Tolkien", Annee = 1954, Genre = "Fantasy", Lu = true });
            livres.Add(new Livre { Titre = "1984", Auteur = "Orwell", Annee = 1949, Genre = "SF", Lu = false });
            livres.Add(new Livre { Titre = "Sherlock Holmes", Auteur = "Conan Doyle", Annee = 1887, Genre = "Policier", Lu = true });
            livres.Add(new Livre { Titre = "Harry Potter", Auteur = "J.K. Rowling", Annee = 1997, Genre = "Fantasy", Lu = false });
        }

        private void RefreshLivresList()
        {
            if (dgvLivres != null)
            {
                dgvLivres.Rows.Clear();
                foreach (var livre in livres)
                {
                    dgvLivres.Rows.Add(livre.Titre, livre.Auteur, livre.Annee, livre.Genre, livre.Lu ? "✓" : "");
                }
            }
        }

        private void AjouterLivre()
        {
            var errors = new List<string>();
            var titre = txtTitre?.Text ?? "";
            var auteur = txtAuteur?.Text ?? "";
            var annee = txtAnnee?.Text ?? "";
            var genre = cmbGenre?.SelectedItem?.ToString() ?? "";

            if (!ValidateTitre(titre, errors)) { }
            if (!ValidateAuteur(auteur, errors)) { }
            if (!ValidateAnnee(annee, errors)) { }
            if (!ValidateGenre(genre, errors)) { }

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Erreurs de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            livres.Add(new Livre
            {
                Titre = titre,
                Auteur = auteur,
                Annee = int.Parse(annee),
                Genre = genre,
                Lu = chkLu?.Checked ?? false
            });

            ClearForm();
            RefreshLivresList();
            MessageBox.Show("Livre ajouté avec succès!");
        }

        private void ModifierLivre()
        {
            if (dgvLivres?.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un livre à modifier.", "Sélection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIndex = dgvLivres.SelectedRows[0].Index;
            
            var errors = new List<string>();
            var titre = txtTitre?.Text ?? "";
            var auteur = txtAuteur?.Text ?? "";
            var annee = txtAnnee?.Text ?? "";
            var genre = cmbGenre?.SelectedItem?.ToString() ?? "";

            if (!ValidateTitre(titre, errors)) { }
            if (!ValidateAuteur(auteur, errors)) { }
            if (!ValidateAnnee(annee, errors)) { }
            if (!ValidateGenre(genre, errors)) { }

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Erreurs de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            livres[selectedIndex] = new Livre
            {
                Titre = titre,
                Auteur = auteur,
                Annee = int.Parse(annee),
                Genre = genre,
                Lu = chkLu?.Checked ?? false
            };

            ClearForm();
            RefreshLivresList();
            MessageBox.Show("Livre modifié avec succès!");
        }

        private void SupprimerLivre()
        {
            if (dgvLivres?.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un livre à supprimer.", "Sélection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce livre ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int selectedIndex = dgvLivres.SelectedRows[0].Index;
                livres.RemoveAt(selectedIndex);
                ClearForm();
                RefreshLivresList();
            }
        }

        private void ChargerLivreSelection()
        {
            if (dgvLivres?.SelectedRows.Count == 0) return;

            int selectedIndex = dgvLivres.SelectedRows[0].Index;
            var livre = livres[selectedIndex];

            if (txtTitre != null) txtTitre.Text = livre.Titre;
            if (txtAuteur != null) txtAuteur.Text = livre.Auteur;
            if (txtAnnee != null) txtAnnee.Text = livre.Annee.ToString();
            if (cmbGenre != null) cmbGenre.SelectedItem = livre.Genre;
            if (chkLu != null) chkLu.Checked = livre.Lu;
        }

        private bool ValidateTitre(string titre, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(titre) || titre.Length < 2)
            {
                errors.Add("Le titre doit contenir au moins 2 caractères.");
                return false;
            }
            return true;
        }

        private bool ValidateAuteur(string auteur, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(auteur) || auteur.Length < 2)
            {
                errors.Add("L'auteur doit contenir au moins 2 caractères.");
                return false;
            }
            return true;
        }

        private bool ValidateAnnee(string annee, List<string> errors)
        {
            if (!int.TryParse(annee, out int year) || year < 1800 || year > DateTime.Now.Year)
            {
                errors.Add($"L'année doit être un nombre entre 1800 et {DateTime.Now.Year}.");
                return false;
            }
            return true;
        }

        private bool ValidateGenre(string genre, List<string> errors)
        {
            if (string.IsNullOrEmpty(genre))
            {
                errors.Add("Veuillez sélectionner un genre.");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            if (txtTitre != null) txtTitre.Text = "";
            if (txtAuteur != null) txtAuteur.Text = "";
            if (txtAnnee != null) txtAnnee.Text = "";
            if (cmbGenre != null) cmbGenre.SelectedIndex = -1;
            if (chkLu != null) chkLu.Checked = false;
        }
    }
}
