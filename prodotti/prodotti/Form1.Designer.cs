private void InitializeComponent()
{
    txtNome = new TextBox();
    txtPrezzo = new TextBox();
    lstProdotti = new ListBox();
    btnAggiungi = new Button();
    btnVisualizza = new Button();
    btnModifica = new Button();
    btnCancella = new Button();
    SuspendLayout();
    // 
    // txtNome
    // 
    txtNome.Location = new Point(53, 21);
    txtNome.Name = "txtNome";
    txtNome.Size = new Size(100, 23);
    txtNome.TabIndex = 0;
    // 
    // txtPrezzo
    // 
    txtPrezzo.Location = new Point(183, 21);
    txtPrezzo.Name = "txtPrezzo";
    txtPrezzo.Size = new Size(54, 23);
    txtPrezzo.TabIndex = 1;
    // 
    // lstProdotti
    // 
    lstProdotti.FormattingEnabled = true;
    lstProdotti.ItemHeight = 15;
    lstProdotti.Location = new Point(292, 34);
    lstProdotti.Name = "lstProdotti";
    lstProdotti.Size = new Size(200, 94);
    lstProdotti.TabIndex = 2;
    // 
    // btnAggiungi
    // 
    btnAggiungi.Location = new Point(39, 184);
    btnAggiungi.Name = "btnAggiungi";
    btnAggiungi.Size = new Size(75, 23);
    btnAggiungi.TabIndex = 3;
    btnAggiungi.Text = "Aggiungi";
    btnAggiungi.UseVisualStyleBackColor = true;
    btnAggiungi.Click += btnAggiungi_Click; // <--- corretto
    // 
    // btnVisualizza
    // 
    btnVisualizza.Location = new Point(136, 184);
    btnVisualizza.Name = "btnVisualizza";
    btnVisualizza.Size = new Size(75, 23);
    btnVisualizza.TabIndex = 4;
    btnVisualizza.Text = "Visualizza";
    btnVisualizza.UseVisualStyleBackColor = true;
    btnVisualizza.Click += btnVisualizza_Click; // <--- collegato
    // 
    // btnModifica
    // 
    btnModifica.Location = new Point(239, 184);
    btnModifica.Name = "btnModifica";
    btnModifica.Size = new Size(75, 23);
    btnModifica.TabIndex = 5;
    btnModifica.Text = "Modifica";
    btnModifica.UseVisualStyleBackColor = true;
    btnModifica.Click += btnModifica_Click; // <--- collegato
    // 
    // btnCancella
    // 
    btnCancella.Location = new Point(337, 184);
    btnCancella.Name = "btnCancella";
    btnCancella.Size = new Size(75, 23);
    btnCancella.TabIndex = 6;
    btnCancella.Text = "Cancella";
    btnCancella.UseVisualStyleBackColor = true;
    btnCancella.Click += btnCancella_Click; // <--- collegato
    // 
    // Form1
    // 
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(600, 300);
    Controls.Add(btnCancella);
    Controls.Add(btnModifica);
    Controls.Add(btnVisualizza);
    Controls.Add(btnAggiungi);
    Controls.Add(lstProdotti);
    Controls.Add(txtPrezzo);
    Controls.Add(txtNome);
    Name = "Form1";
    Text = "Gestione Prodotti";
    ResumeLayout(false);
    PerformLayout();
}
