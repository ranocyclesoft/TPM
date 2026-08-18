<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="access_denied.aspx.vb" Inherits="WebTPM.access_denied" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper"> 
        <!-- Main content -->
        <section class="content">
            <div class="container-fluid">
                <div class="row">
                    <div class="col-sm-6 offset-3">
                        <div class="text-center mt-5">
                            <h1>403</h1>
                            <h4 class="text-uppercase text-danger mt-3">Un-Authorized Access</h4>
                            <p class="text-info mt-3">To allow access into specific page or resources please use the Group Access.
                                <br />
                                Please contact your system administrator for more assistance.</p>
                            <p class="text-muted mt-3">We're sorry but you are not authorized to access the page you requested.</p> 
                            <a class="btn btn-primary" href="javascript:history.back()">Back</a>
                        </div>

                    </div>
                    <!-- end col -->
                </div>
                <!-- end row -->
            </div>
        </section>
    </div>

</asp:Content>
