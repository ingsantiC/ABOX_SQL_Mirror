<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CompressDocumentViewModel>" %>

<style>
    .container-relations {
        margin: 0;
        display: inline-block;
        width: 100%
    }
    .doc-relation {
        margin-bottom: 8px;
    }
    .icon-mimeType {
        margin: 0;
        float: left;
    }
    .relation-nameAndCode {
        margin: 0;
        display: block;
    }
    .relation-folder {
        margin-top: 2px;
        display:flex;
    }
    .icon-folder {
        margin-right: 3px;
    }
    .name-code {
        margin: 0;
    }
    .img-icon>img {
        width: 30px;
    }
    .containerData {
        display: grid;
    }
    #grid1 {
        width: 100%;
        float: left;
        clear: none;
        display: block;
        margin-left: 1rem;
    }
</style>
<div class="containerData">
    <div class="pricipalData">
        <table class="grid" id="grid1" display: block; margin-left: 1rem;">
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Code")%>:</td>
                <td class="tcolumna2"><%=Model.Item.Code%> <%=Html.IdentificationInformationExpander("additionalIdentificationInformation", Model.Item.AboxId)%></td>

            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, DocumentType")%>:</td>
                <td style="padding-bottom: .5rem;" >
                    <% if (Model.ExistDocumentType && Model.Item.DocumentTypeCompressed != null)
                        {
                            if (Model.DocumentTypeActive != null)
                            {
                                Html.ShowImageLink(Model.DocumentTypeActive.Image, FileRepository.ImageTypeRepository,
                                                 Model.DocumentTypeActive.Name.SingleString,
                                                 new Guid(DocumentType.DefaultDocTypeImageId), "width='16'",
                                                 Url.Action("Show", "DocumentTypes",
                                                            new { area = "Document", id = Model.DocumentTypeActive.Id }, null));
                                if (Model.DocumentTypeActive.IsLocked)
                                {
                                    Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, BlockedDocumentType"));
                                }
                            }
                            Response.Write(Html.ActionLink(Model.Item.DocumentTypeCompressed.Code+" - "+ Model.Item.DocumentTypeCompressed.Name, "Show", "DocumentTypes", new { area = "Document", id = Model.Item.DocumentTypeCompressed.AboxId }, null)); %>
                            <div style="display: inline-block" moredetails="Document/Documents/GetMinDocumentTypeInfo">
                                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.DocumentTypeCompressed.AboxId})%>
                            </div>
                      <%}
                       else if (Model.Item.DocumentTypeCompressed != null)
                       {
                          
                           Response.Write(Model.Item.DocumentTypeCompressed.Name); %>
                           <div style="display: inline-block" moredetails="Document/Compress/GetMinDocumentTypeCompressedInfo">
                                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.DocumentTypeCompressed.Id})%>
                           </div>
                    <%}
                        else if (Model.Item.TrdId != Guid.Empty)
                        {
                            Response.Write(Model.Item.Trd.Name); %>
                           <div style="display: inline-block" moredetails="Document/Compress/GetMinTrdInfo">
                                <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.Trd.Id})%>
                           </div>
                      <%}
                    %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" ><%=Html.Resource("Core,Class")%>: </td>
<td><%=string.IsNullOrEmpty(Model.Item .ModeClass ) ?"": Model.Item.ModeClass %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Author")%>:</td>
                <td class="tcolumna2">
                    <%= Model.Item.Author %>          
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%
                        if (Model.Item.FolderCompressed != null)
                        {
                            if(Model.Item.FolderCompressed.FolderTypeCompressed != null) {
                                if (Model.Item.FolderCompressed.FolderTypeCompressed.Entity.ToLower() == "casefolder")
                                {%>
                                <%=Html.Resource("Document, CaseFolder")%>:
                                <%
                                }
                                else
                                {%>
                                <%=Html.Resource("Document, ParentFolder")%>:
                                <%
                                }
                            }
                            else if (Model.Item.FolderCompressed.TrdId != Guid.Empty)
                            {
                                if (Model.Item.FolderCompressed.Trd.EntityTypeRef != null && Model.Item.FolderCompressed.Trd.EntityTypeRef.Entity.ToLower() == "casefoldertype")
                                {%>
                                    <%=Html.Resource("Document, CaseFolder")%>:
                                <%}
                                else
                                {%>
                                    <%=Html.Resource("Document, ParentFolder")%>:
                                <%
                                }
                            }
                        }
                    %>
                </td>
                <td style="padding-bottom: .5rem;">

                    <% if (Model.ExistFolder && Model.Item.FolderCompressed != null)
                        {
                            if (Model.FolderActive != null)
                            {
                                if (string.Equals(Model.FolderActive.EntityDiscriminator, "casefolder", StringComparison.OrdinalIgnoreCase))
                                {
                                    Response.Write(Html.ActionLink( Model.Item.FolderCompressed.Name+" ["+ Model.Item.FolderCompressed.Code+"]" , "Contents", "CaseFolders", new { Id = Model.Item.FolderCompressed.AboxId, area = "Document" }, null));
                                }

                                if (string.Equals(Model.FolderActive.EntityDiscriminator, "folder", StringComparison.OrdinalIgnoreCase))
                                {
                                    Response.Write(Html.ActionLink(Model.Item.FolderCompressed.Name+" ["+ Model.Item.FolderCompressed.Code+"]", "Explore", "Browser", new { Id = Model.Item.FolderCompressed.AboxId, area = "Document" }, null));
                                }
                            }
                            else
                            {
                                if (Model.Item.FolderCompressed.FolderTypeCompressed.Entity.ToLower() == "casefolder")
                                {
                                    Response.Write(Html.ActionLink(Model.Item.FolderCompressed.Name+" ["+ Model.Item.FolderCompressed.Code+"]", "Contents", "CaseFolders", new { Id = Model.Item.FolderCompressed.AboxId, area = "Document" }, null));
                                }
                                else
                                {
                                    Response.Write(Html.ActionLink(Model.Item.FolderCompressed.Name+" ["+ Model.Item.FolderCompressed.Code+"]" , "Explore", "Browser", new { Id = Model.Item.FolderCompressed.AboxId, area = "Document" }, null));
                                }
                            }
                        }
                        else
                        {
                            Response.Write(Model.Item.FolderCompressed.Name); %>
                            <div style="display: inline-block" moredetails = "Document/Compress/GetMinFolderCompressedInfo">
                                <%=Html.Image(Url.Content("~/Content/Images/help.png"), new { Id = Model.Item.FolderCompressed.Id })%>
                            </div>
                            <%
                        }
                    %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, DateCreated") %>:</td>
                <td class="tcolumna2"><%= Model.Item.DateCreated.ToLocalTime()  %> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, DateModified") %>:</td>
                <td class="tcolumna2"><%= Model.Item.DateModified.ToLocalTime() %> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, OfficialDateDocument") %>:</td>              
                <td class="tcolumna2"><%= Model.Item.OfficialDate.HasValue ? Model.Item.OfficialDate.Value.ToLocalTime().ToString() : string.Empty %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Description") %>:</td>
                <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.Description)%></td>
            </tr>
             <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Format") %>:</td>
                <td class="tcolumna2"><%=Html.Image(Model.Item.FieldFormat == "paper" ? Url.Content("/Content/Images/paper.png"): Model.Item.FieldFormat == "electronic" ? Url.Content("/Content/Images/electronic.png") : Model.Item.FieldFormat == "object" ? Url.Content("/Content/Images/object.png") : Url.Content("/Content/Images/reject.png"), Model.Item.FieldFormat == "paper" ? Html.Resource("FORMATO PAPEL"): Model.Item.FieldFormat == "electronic" ? Html.Resource("FORMATO ELECTRONICO") :  Model.Item.FieldFormat == "object" ? Html.Resource("FORMATO OBJETO") : Html.Resource("FORMATO NO DEFINIDO"))%></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Source") %>:</td>
                <td class="tcolumna2"><%= Model.Item.DataSourceCompress != null ? Model.Item.DataSourceCompress.Name : "" %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, LevelRisk") %>:</td>
                <td class="tcolumna2"><%=Model.levelRisk  %></td>

            </tr>
        </table>
    </div>
    <div class="extraData" style="margin-top: 1rem;">
        <%= Model.GetDocumentAnnexos(Html,Model.Item) %>

        <%= Model.GetVersions(Html,Model.Item) %>

        <%= Model.GetDocumentRelations(Html,Model.Item) %>

    </div>
</div>
        
         