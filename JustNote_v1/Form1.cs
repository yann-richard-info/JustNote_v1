using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;

namespace JustNote_v1
{
    public partial class Form1 : Form
    {
        List<Annonce> listeAnnonces = new List<Annonce>();
        GMapOverlay couche = new GMapOverlay("annonces");

        double latClic, lngClic;
        bool lieuChoisi = false;
        Point positionAppui;

        public Form1()
        {
            InitializeComponent();

            GMapProvider.UserAgent = "JustNote/1.0 (projet etudiant IUT GEII)";

            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            gMapControl1.MapProvider = GMapProviders.OpenStreetMap;
            gMapControl1.Position = new PointLatLng(45.4397, 4.3872); // Saint-Étienne
            gMapControl1.MinZoom = 2;
            gMapControl1.MaxZoom = 18;
            gMapControl1.Zoom = 13;
            gMapControl1.ShowCenter = false;
            gMapControl1.DragButton = MouseButtons.Left;
            gMapControl1.Overlays.Add(couche);

            // Les fils : événement += méthode qui répond
            gMapControl1.MouseDown += gMapControl1_MouseDown;
            gMapControl1.MouseClick += gMapControl1_MouseClick;
            gMapControl1.OnMarkerClick += gMapControl1_OnMarkerClick;
            listBoxAnnonces.Click += OuvrirAnnonce;
        }

        private void gMapControl1_MouseDown(object? sender, MouseEventArgs e)
        {
            positionAppui = e.Location;
        }

        private void gMapControl1_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (Math.Abs(e.X - positionAppui.X) > 5 || Math.Abs(e.Y - positionAppui.Y) > 5)
                return;

            PointLatLng p = gMapControl1.FromLocalToLatLng(e.X, e.Y);
            latClic = p.Lat;
            lngClic = p.Lng;
            lieuChoisi = true;

            LabelCoord.Text = "Lat : " + latClic.ToString("F5") + "  Lng : " + lngClic.ToString("F5");
        }

       
        private void AjouterMarqueur(Annonce a)
        {
            GMarkerGoogle marqueur = new GMarkerGoogle(new PointLatLng(a.Lat, a.Lng), GMarkerGoogleType.red);
            marqueur.Tag = a;
            marqueur.ToolTipText = a.Titre;
            marqueur.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            couche.Markers.Add(marqueur);

            listBoxAnnonces.Items.Add(a);
        }

        private void BtnPublier_Click_1(object? sender, EventArgs e)
        {
            if (!lieuChoisi)
            {
                MessageBox.Show("Clique d'abord sur la carte pour indiquer où tu as besoin d'aide.");
                return;
            }
            
            Annonce a = new Annonce();
            a.Titre = textTitre.Text;
            a.Description = txtDescription.Text;
            a.Lat = latClic;
            a.Lng = lngClic;
            listeAnnonces.Add(a);

            AjouterMarqueur(a);

            lieuChoisi = false;
            LabelCoord.Text = "";
            textTitre.Clear();
            txtDescription.Clear();
        }

        // Clic sur un point rouge
        private void gMapControl1_OnMarkerClick(GMapMarker item, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            Annonce? a = item.Tag as Annonce;
            if (a != null)
                MessageBox.Show(a.Detail(), a.Titre);
        }

        // Clic sur une ligne de la liste (le fil est tiré dans le constructeur)
        private void OuvrirAnnonce(object? sender, EventArgs e)
        {
            Annonce? a = listBoxAnnonces.SelectedItem as Annonce;
            if (a != null)
                MessageBox.Show(a.Detail(), a.Titre);
        }

        // ---- Méthodes vides réclamées par Form1.Designer.cs : ne pas supprimer ----
        private void Form1_Load(object? sender, EventArgs e) { }
        private void gMapControl1_Load(object? sender, EventArgs e) { }
        private void flowLayoutPanel1_Paint(object? sender, PaintEventArgs e) { }
        private void panel2_Paint(object? sender, PaintEventArgs e) { }
        private void textTitre_TextChanged(object? sender, EventArgs e) { }
        private void LabelCoord_Click(object? sender, EventArgs e) { }
        private void txtDescription_TextChanged(object? sender, EventArgs e) { }
        private void pictureBox1_Click(object? sender, EventArgs e) { }
        private void listBoxAnnonces_SelectedIndexChanged(object? sender, EventArgs e) { }
    }
}