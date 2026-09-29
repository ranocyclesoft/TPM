<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="FileViewer.aspx.vb" Inherits="WebTPM.FileViewer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>TFS | Fleet Web Application</title>
    <link rel="shortcut icon" href="<%=ResolveUrl("~") %>dist/img/tpm_logo.jpg" />
    <!-- Google Font: Source Sans Pro -->
    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,400i,700&display=fallback" />
    <!-- Font Awesome -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>plugins/fontawesome-free/css/all.min.css" />
    <!-- icheck bootstrap -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>plugins/icheck-bootstrap/icheck-bootstrap.min.css" />
    <!-- Theme style -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>dist/css/adminlte.min.css" />

    <!-- Toastr -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>plugins/toastr/toastr.min.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="card">
            <div class="alert alert-danger alert-dismissible" id="pnlAlert" runat="server" visible="false">
                <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                <h5><i class="icon fas fa-ban"></i>Alert!</h5>
                <asp:Label runat="server" ID="lblAlert"></asp:Label>
            </div>
            <div class="alert alert-warning alert-dismissible" id="pnlWarning" runat="server" visible="false">
                <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                <asp:Label runat="server" ID="lblWarning"></asp:Label>
            </div>
        </div>
    </form>

    <!-- jQuery -->
    <script src="<%=ResolveUrl("~") %>plugins/jquery/jquery.min.js"></script>
    <!-- Bootstrap 4 -->
    <script src="<%=ResolveUrl("~") %>plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <!-- AdminLTE App -->
    <script src="<%=ResolveUrl("~") %>dist/js/adminlte.min.js"></script>
    <!-- Toastr -->
    <script src="<%=ResolveUrl("~") %>plugins/toastr/toastr.min.js"></script>
</body>
</html>
