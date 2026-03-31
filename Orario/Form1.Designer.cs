namespace Orario
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(LocalDataStoreSlot disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponents()
        {
            this.components = new System.ComponentModel.Container();
            this.lblOrologio = new System.Windows.Forms.Label();
            this.btnEsci = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendedLayout();

            this.lblOrologio.AutoSize = true;

        }
    }
}
