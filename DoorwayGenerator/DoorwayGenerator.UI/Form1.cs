using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DoorwayGenerator.Core.Models;
using DoorwayGenerator.Core.Services;

namespace DoorwayGenerator.UI
{
    public partial class MainForm : Form
    {
        private TemplateProcessor _templateProcessor;
        private DoorwayGenerator.Core.Services.DoorwayGenerator _doorwayGenerator;
        private SEOOptimizer _seoOptimizer;
        private KeywordResearcher _keywordResearcher;
        private ContentGenerator _contentGenerator;
        private Template? _currentTemplate;

        public MainForm()
        {
            InitializeComponent();
            
            _templateProcessor = new TemplateProcessor();
            _doorwayGenerator = new Core.Services.DoorwayGenerator();
            _seoOptimizer = new SEOOptimizer();
            _keywordResearcher = new KeywordResearcher();
            _contentGenerator = new ContentGenerator();
            
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Setup form controls
            btnLoadTemplate.Click += BtnLoadTemplate_Click;
            btnGenerate.Click += BtnGenerate_Click;
            btnAddKeyword.Click += BtnAddKeyword_Click;
            btnRemoveKeyword.Click += BtnRemoveKeyword_Click;
        }

        private void BtnLoadTemplate_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "HTML Files (*.html)|*.html|All Files (*.*)|*.*";
                openFileDialog.Title = "Select WordPress Template";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _currentTemplate = _templateProcessor.LoadWordPressTemplate(openFileDialog.FileName);
                        
                        lblTemplateInfo.Text = $"Loaded: {_currentTemplate.Name}";
                        txtTemplatePath.Text = openFileDialog.FileName;
                        
                        // Show found macros
                        lstMacros.Items.Clear();
                        foreach (var macro in _currentTemplate.Macros)
                        {
                            lstMacros.Items.Add(macro);
                        }
                        
                        MessageBox.Show("Template loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading template: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnAddKeyword_Click(object sender, EventArgs e)
        {
            var keyword = txtNewKeyword.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                lstKeywords.Items.Add(keyword);
                txtNewKeyword.Clear();
            }
        }

        private void BtnRemoveKeyword_Click(object sender, EventArgs e)
        {
            if (lstKeywords.SelectedIndex >= 0)
            {
                lstKeywords.Items.RemoveAt(lstKeywords.SelectedIndex);
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (_currentTemplate == null)
            {
                MessageBox.Show("Please load a template first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get keywords
                var keywords = new List<string>();
                foreach (string keyword in lstKeywords.Items)
                {
                    keywords.Add(keyword.ToString());
                }

                // Create doorway page
                var page = new DoorwayPage
                {
                    Title = txtTitle.Text,
                    Content = txtContent.Text,
                    Url = txtUrl.Text,
                    Category = txtCategory.Text,
                    Location = txtLocation.Text,
                    Keywords = keywords
                };

                // Add meta tags
                page.MetaTags["title"] = txtTitle.Text;
                page.MetaTags["description"] = txtDescription.Text;

                // Optimize for SEO
                _seoOptimizer.OptimizeForSEO(page);

                // Generate doorway pages
                var pages = new List<DoorwayPage> { page };
                
                using (var folderDialog = new FolderBrowserDialog())
                {
                    folderDialog.Description = "Select output directory for doorway pages";
                    
                    if (folderDialog.ShowDialog() == DialogResult.OK)
                    {
                        _doorwayGenerator.GenerateDoorwayPages(pages, _currentTemplate, folderDialog.SelectedPath);
                        
                        MessageBox.Show("Doorway pages generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating doorway pages: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}