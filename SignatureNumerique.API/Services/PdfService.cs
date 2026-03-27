using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SignatureNumerique.API.Models;

namespace SignatureNumerique.API.Services;

public class PdfService
{
    public byte[] GenerateMemberListPdf(List<Member> members)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11));

                // En-tête
                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("REGISTRE DES SIGNATURES NUMÉRIQUES")
                                .FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
                            c.Item().Text($"Généré le {DateTime.Now:dd/MM/yyyy à HH:mm}")
                                .FontSize(9).FontColor(Colors.Grey.Medium);
                        });
                        row.ConstantItem(80).Height(50).Placeholder();
                    });
                    col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Darken1);
                });

                // Contenu
                page.Content().PaddingVertical(20).Column(col =>
                {
                    col.Item().Text($"Total des membres : {members.Count}")
                        .Bold().FontSize(12).FontColor(Colors.Grey.Darken2);

                    col.Item().PaddingTop(15).Table(table =>
                    {
                        // Définir les colonnes
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);   // #
                            columns.RelativeColumn(3);    // Nom
                            columns.RelativeColumn(3);    // Email
                            columns.RelativeColumn(2);    // Rôle
                            columns.RelativeColumn(2);    // Organisation
                            columns.ConstantColumn(70);   // Signature
                            columns.RelativeColumn(2);    // Date
                        });

                        // En-têtes du tableau
                        table.Header(header =>
                        {
                            static IContainer HeaderCell(IContainer c) =>
                                c.DefaultTextStyle(x => x.Bold().FontColor(Colors.White))
                                 .Background(Colors.Blue.Darken2)
                                 .PaddingHorizontal(6).PaddingVertical(8);

                            header.Cell().Element(HeaderCell).Text("#");
                            header.Cell().Element(HeaderCell).Text("Nom Complet");
                            header.Cell().Element(HeaderCell).Text("Email");
                            header.Cell().Element(HeaderCell).Text("Rôle");
                            header.Cell().Element(HeaderCell).Text("Organisation");
                            header.Cell().Element(HeaderCell).Text("Signature");
                            header.Cell().Element(HeaderCell).Text("Date");
                        });

                        // Lignes de données
                        for (int i = 0; i < members.Count; i++)
                        {
                            var member = members[i];
                            var isEven = i % 2 == 0;
                            var bgColor = isEven ? Colors.Grey.Lighten4 : Colors.White;

                            static IContainer DataCell(IContainer c, string bg) =>
                                c.Background(bg).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                 .PaddingHorizontal(6).PaddingVertical(6);

                            int index = i; // capture for lambda

                            table.Cell().Element(c => DataCell(c, bgColor))
                                 .Text($"{index + 1}").FontColor(Colors.Grey.Medium);

                            table.Cell().Element(c => DataCell(c, bgColor))
                                 .Text(member.FullName).Bold();

                            table.Cell().Element(c => DataCell(c, bgColor))
                                 .Text(member.Email).FontSize(9).FontColor(Colors.Blue.Medium);

                            table.Cell().Element(c => DataCell(c, bgColor))
                                 .Text(member.Role);

                            table.Cell().Element(c => DataCell(c, bgColor))
                                 .Text(member.Organization);

                            // Afficher la signature si disponible
                            table.Cell().Element(c => DataCell(c, bgColor)).Column(sigCol =>
                            {
                                if (!string.IsNullOrWhiteSpace(member.SignatureBase64))
                                {
                                    try
                                    {
                                        var base64Data = member.SignatureBase64
                                            .Replace("data:image/png;base64,", "")
                                            .Replace("data:image/jpeg;base64,", "");
                                        var imgBytes = Convert.FromBase64String(base64Data);
                                        sigCol.Item().Height(40).Image(imgBytes, ImageScaling.FitArea);
                                    }
                                    catch
                                    {
                                        sigCol.Item().Text("Sig. invalide").FontSize(8).FontColor(Colors.Red.Medium);
                                    }
                                }
                                else
                                {
                                    sigCol.Item().Text("—").FontColor(Colors.Grey.Medium);
                                }
                            });

                            table.Cell().Element(c => DataCell(c, bgColor))
                                 .Text(member.SignedAt.ToString("dd/MM/yyyy")).FontSize(9);
                        }
                    });
                });

                // Pied de page
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Signature Numérique — Page ").FontSize(9).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(9).FontColor(Colors.Grey.Medium);
                    text.Span(" / ").FontSize(9).FontColor(Colors.Grey.Medium);
                    text.TotalPages().FontSize(9).FontColor(Colors.Grey.Medium);
                });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateSingleMemberPdf(Member member)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(50);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Column(col =>
                {
                    col.Item().Text("CERTIFICAT DE SIGNATURE NUMÉRIQUE")
                        .FontSize(20).Bold().FontColor(Colors.Blue.Darken2).AlignCenter();
                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Blue.Darken1);
                });

                page.Content().PaddingVertical(30).Column(col =>
                {
                    col.Item().Background(Colors.Blue.Lighten5)
                        .Border(1).BorderColor(Colors.Blue.Lighten2)
                        .Padding(20).Column(info =>
                    {
                        info.Item().Text("Informations du Membre").Bold().FontSize(14)
                            .FontColor(Colors.Blue.Darken2);
                        info.Item().PaddingTop(10).Row(r =>
                        {
                            r.ConstantItem(120).Text("Nom complet :").Bold();
                            r.RelativeItem().Text(member.FullName);
                        });
                        info.Item().PaddingTop(6).Row(r =>
                        {
                            r.ConstantItem(120).Text("Email :").Bold();
                            r.RelativeItem().Text(member.Email).FontColor(Colors.Blue.Medium);
                        });
                        info.Item().PaddingTop(6).Row(r =>
                        {
                            r.ConstantItem(120).Text("Rôle :").Bold();
                            r.RelativeItem().Text(member.Role);
                        });
                        info.Item().PaddingTop(6).Row(r =>
                        {
                            r.ConstantItem(120).Text("Organisation :").Bold();
                            r.RelativeItem().Text(member.Organization);
                        });
                        info.Item().PaddingTop(6).Row(r =>
                        {
                            r.ConstantItem(120).Text("Date de signature :").Bold();
                            r.RelativeItem().Text(member.SignedAt.ToString("dd MMMM yyyy à HH:mm"));
                        });
                    });

                    // Bloc Signature
                    col.Item().PaddingTop(25).Column(sigCol =>
                    {
                        sigCol.Item().Text("Signature Numérique").Bold().FontSize(14)
                            .FontColor(Colors.Blue.Darken2);
                        sigCol.Item().PaddingTop(10).Border(1).BorderColor(Colors.Grey.Lighten1)
                            .Padding(10).Column(s =>
                        {
                            if (!string.IsNullOrWhiteSpace(member.SignatureBase64))
                            {
                                try
                                {
                                    var base64Data = member.SignatureBase64
                                        .Replace("data:image/png;base64,", "");
                                    var imgBytes = Convert.FromBase64String(base64Data);
                                    s.Item().Height(120).Image(imgBytes, ImageScaling.FitArea);
                                }
                                catch
                                {
                                    s.Item().Text("Signature non disponible").FontColor(Colors.Grey.Medium);
                                }
                            }
                            else
                            {
                                s.Item().Height(80).Text("Aucune signature").FontColor(Colors.Grey.Medium);
                            }
                        });
                    });

                    // Identifiant unique
                    col.Item().PaddingTop(20).Text($"ID du certificat : {member.Id}")
                        .FontSize(9).FontColor(Colors.Grey.Medium);
                });

                page.Footer().AlignCenter().Text($"Document généré le {DateTime.Now:dd/MM/yyyy à HH:mm}")
                    .FontSize(9).FontColor(Colors.Grey.Medium);
            });
        }).GeneratePdf();
    }
}