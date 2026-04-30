<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="changepassword.aspx.vb" Inherits="WebTPM.changepassword" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
     <title>TFS | Fleet Web Application</title>
    
    <link rel="shortcut icon" href="<%=ResolveUrl("~") %>dist/img/tpm_logo.jpg" />
    <!-- Google Font: Source Sans Pro -->
    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,400i,700&display=fallback">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>plugins/fontawesome-free/css/all.min.css">
    <!-- icheck bootstrap -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>plugins/icheck-bootstrap/icheck-bootstrap.min.css">
    <!-- Theme style -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>dist/css/adminlte.min.css">
</head>
<body class="hold-transition login-page fullbg">
    <div class="login-box">
        <div class="card card-outline card-primary">
            <div class="card-header text-center">
               <a href="Default" class="text-success">
                    <span>
                        <img src="<%=ResolveUrl("~") %>dist/img/tpm_logo.jpg" alt="" width="150">
                    </span>
                </a>
            </div>
            <div class="card-body">
                <p class="login-box-msg">You are only one step a way from your new password, recover your password now.</p>
                <form action="#" runat="server">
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
                    <div class="input-group mb-3">
                        <asp:TextBox ID="txtOldPassword" CssClass="form-control" TextMode="Password" placeholder="Old Password" runat="server" AutoComplete="Off" AutoCompleteType="Disabled" TabIndex="1"></asp:TextBox>
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-lock"></span>
                            </div>
                        </div>
                    </div>
                    <div class="input-group mb-3">
                        <asp:TextBox ID="txtNewPassword" CssClass="form-control" TextMode="Password" placeholder="New Password" runat="server" AutoComplete="Off" AutoCompleteType="Disabled" TabIndex="2"></asp:TextBox>
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-lock"></span>
                            </div>
                        </div>
                    </div>
                    <div class="input-group mb-3">
                        <asp:TextBox ID="txtReEnterPassword" CssClass="form-control" TextMode="Password" placeholder="Re-Enter New Password" runat="server" AutoComplete="Off" AutoCompleteType="Disabled" TabIndex="3"></asp:TextBox>
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-lock"></span>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12">
                            <asp:Button ID="btnChange" runat="server" Text="Change Password" CssClass="Btn btn-primary btn-block" />
                        </div>
                        <!-- /.col -->
                    </div>
                </form>

                <p class="mt-3 mb-1">
                    <a href="Default">Login</a>
                </p>
            </div>
            <!-- /.login-card-body -->
        </div>
    </div>
    <!-- /.login-box -->

    <!-- jQuery -->
    <script src="<%=ResolveUrl("~") %>plugins/jquery/jquery.min.js"></script>
    <!-- Bootstrap 4 -->
    <script src="<%=ResolveUrl("~") %>plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <!-- AdminLTE App -->
    <script src="<%=ResolveUrl("~") %>dist/js/adminlte.min.js"></script>
     <style>
        .fullbg {
            background-image: url("<%=ResolveUrl("~") %>dist/img/tpm_truck2.jpg");
            -webkit-background-size: cover;
            -moz-background-size: cover;
            -o-background-size: cover;
            background-size: cover;
        }
    </style>
</body>
</html>

