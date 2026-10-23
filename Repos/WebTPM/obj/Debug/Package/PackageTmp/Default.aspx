<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="WebTPM._Default" %>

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

    <!-- Toastr -->
    <link rel="stylesheet" href="<%=ResolveUrl("~") %>plugins/toastr/toastr.min.css">
</head>
<body class="hold-transition login-page fullbg">
    <div class="login-box">
        <!-- /.login-logo -->
        <div class="card card-outline card-primary">
            <div class="card-header text-center">
                <a href="Default" class="text-success">
                    <span>
                        <img src="<%=ResolveUrl("~") %>dist/img/tpm_logo.jpg" alt="" width="150">
                    </span>
                </a>
            </div>
            <div class="card-body">
                <p class="login-box-msg">Sign in to start your session</p>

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
                        <asp:TextBox ID="txtUsername" CssClass="form-control" runat="server" placeholder="Username" AutoComplete="Off" AutoCompleteType="Disabled"></asp:TextBox>
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-envelope"></span>
                            </div>
                        </div>
                    </div>
                    <div class="input-group mb-3">
                        <asp:TextBox ID="txtPassword" CssClass="form-control" TextMode="Password" placeholder="Password" runat="server" AutoComplete="Off" AutoCompleteType="Disabled"></asp:TextBox>
                        <div class="input-group-append">
                            <div class="input-group-text">
                                <span class="fas fa-lock"></span>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-8">
                           <%-- <asp:LinkButton ID="lnkForgotPassword" runat="server">Forgot Password</asp:LinkButton>--%>
                            <%--<div class="icheck-primary">
                                <input type="checkbox" id="remember">
                                <label for="remember">
                                    Remember Me
             
                                </label>
                            </div>--%>
                        </div>
                        <!-- /.col -->
                        <div class="col-4">
                            <asp:Button ID="btnSignIn" runat="server" Text="Sign In" class="btn btn-primary btn-block" />
                        </div>
                        <!-- /.col -->
                    </div>
                </form>
            </div>
            <%--
            <button type="button" class="btn btn-success toastrDefaultSuccess">
                Launch Success Toast           
            </button>
            <button type="button" class="btn btn-info toastrDefaultInfo">
                Launch Info Toast           
            </button>
            <button type="button" class="btn btn-danger toastrDefaultError">
                Launch Error Toast           
            </button>
            <button type="button" class="btn btn-warning toastrDefaultWarning">
                Launch Warning Toast           
            </button>--%>
            <!-- /.card-body -->
        </div>
        <!-- /.card -->
    </div>
    <!-- /.login-box -->

    <!-- jQuery -->
    <script src="<%=ResolveUrl("~") %>plugins/jquery/jquery.min.js"></script>
    <!-- Bootstrap 4 -->
    <script src="<%=ResolveUrl("~") %>plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <!-- AdminLTE App -->
    <script src="<%=ResolveUrl("~") %>dist/js/adminlte.min.js"></script>
    <!-- Toastr -->
    <script src="<%=ResolveUrl("~") %>plugins/toastr/toastr.min.js"></script>
    <script type="text/javascript">  
        $(function () {
            $('.toastrDefaultSuccess').click(function () {
                toastr.success('Lorem ipsum dolor sit amet, consetetur sadipscing elitr.')
            });
            $('.toastrDefaultInfo').click(function () {
                toastr.info('Lorem ipsum dolor sit amet, consetetur sadipscing elitr.')
            });
            $('.toastrDefaultError').click(function () {
                toastr.error('Lorem ipsum dolor sit amet, consetetur sadipscing elitr.')
            });
            $('.toastrDefaultWarning').click(function () {
                toastr.warning('Lorem ipsum dolor sit amet, consetetur sadipscing elitr.')
            });
        })

        function errMsg() {
            debugger;
            toastr.error('Lorem ipsum dolor sit amet, consetetur sadipscing elitr.')
        }
    </script>
     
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

