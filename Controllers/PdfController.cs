using DinkToPdf;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using wahab.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using wahab.models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using DinkToPdf.Contracts;

public class PdfController : Controller
{
    private readonly IConverter _converter;
    private readonly IViewRenderService _viewRenderService;

    public PdfController(
        IConverter converter,
        IViewRenderService viewRenderService)
    {
        _converter = converter;
        _viewRenderService = viewRenderService;
    }

    public async Task<IActionResult> Simple()
    {
        var model = new LoginModel
        {
            Username = "Vignesh",
            Email = "test@email.com",
            Password = "nghggugufcgbvtyg",
            UCaptcha = "rfgvbhjun"
        };

        var html = await _viewRenderService
            .RenderToStringAsync("Pdf/Simple", model);

        var doc = new HtmlToPdfDocument()
        {
            GlobalSettings = {
                PaperSize = PaperKind.A4
            },
            Objects = {
                new ObjectSettings {
                    HtmlContent = html,
                    WebSettings = { DefaultEncoding = "utf-8" }
                }
            }
        };

        var pdf = _converter.Convert(doc);

        return File(pdf, "application/pdf", "simple.pdf");
    }
}