using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MinhaCarteira.AppCliente.Models;

namespace MinhaCarteira.AppCliente.Filter;

public class BreadcrumbActionFilter : ActionFilterAttribute
{
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.HttpContext.Request.Path.HasValue &&
            context.HttpContext.Request.Path.Value.Contains("Api"))
        {
            // This is an API request.  
            base.OnActionExecuted(context);
            return;
        }

        var breadcrumbs = this.ConfigureBreadcrumb(context);

        var controller = context.Controller as Controller;
        controller.ViewBag.Breadcrumbs = breadcrumbs;

        base.OnActionExecuted(context);
    }


    private List<Breadcrumb> ConfigureBreadcrumb(ActionExecutedContext context)
    {
        var routeValues = context?.HttpContext?.Request?.RouteValues;
        var breadcrumbList = new List<Breadcrumb>();
        var homeControllerName = "Home";
        var area = routeValues == null || !routeValues.ContainsKey("area")
            ? string.Empty
            : routeValues["area"].ToString();


        breadcrumbList.Add(new Breadcrumb(
            text: "Página inicial",
            action: "Index",
            controller: homeControllerName, // Change this controller name to match your Home Controller.
            area: area,
            active: true));

        if (context.HttpContext.Request.Path.HasValue)
        {
            var pathSplit = context.HttpContext.Request.Path.Value.Split("/");
            var acoes = ObterAcoes(context);

            for (var i = 0; i < pathSplit.Length; i++)
            {

                var ehController = ExisteController(acoes, pathSplit[i], area);
                if (ehController && ExisteAcao(acoes, pathSplit[i], "Index", area))
                {
                    breadcrumbList.Add(new Breadcrumb(
                        text: CamelCaseSpacing(pathSplit[i]),
                        action: "Index",
                        controller: pathSplit[i],
                        area: area,
                        active: true));

                    if (i + 1 < pathSplit.Length && string.Compare(pathSplit[i + 1], "Index", true) == 0)
                    {
                        // This is the last element in the breadcrumb list. This should be disabled.
                        breadcrumbList.LastOrDefault().Active = false;

                        // Next path item is the Index method. We can escape from this method now.
                        return breadcrumbList;
                    }
                }

                if (i - 1 > 0 && ExisteAcao(acoes, pathSplit[i - 1], pathSplit[i], area))
                {
                    // We've found an endpoint on the previous controller.
                    breadcrumbList.Add(new Breadcrumb(
                        text: CamelCaseSpacing(pathSplit[i]),
                        action: pathSplit[i],
                        controller: pathSplit[i - 1],
                        area: area,
                        active: false));
                }
            }
        }

        // There will always be at least 1 entry in the breadcrumb list. The last element should always be disabled.
        breadcrumbList.LastOrDefault().Active = false;

        return breadcrumbList;
    }

    private static IReadOnlyList<ActionDescriptor> ObterAcoes(ActionExecutedContext context)
        => (context.HttpContext.RequestServices
                ?.GetService(typeof(IActionDescriptorCollectionProvider))
                as IActionDescriptorCollectionProvider)
            ?.ActionDescriptors.Items
            ?? [];

    private static bool ExisteController(IReadOnlyList<ActionDescriptor> acoes, string controller, string area)
        => acoes.OfType<ControllerActionDescriptor>().Any(a =>
            a.ControllerName.Equals(controller, StringComparison.OrdinalIgnoreCase) &&
            (string.IsNullOrWhiteSpace(area) || Area(a).Equals(area, StringComparison.OrdinalIgnoreCase)));

    private static bool ExisteAcao(IReadOnlyList<ActionDescriptor> acoes, string controller, string action, string area)
        => acoes.OfType<ControllerActionDescriptor>().Any(a =>
            a.ControllerName.Equals(controller, StringComparison.OrdinalIgnoreCase) &&
            a.ActionName.Equals(action, StringComparison.OrdinalIgnoreCase) &&
            (string.IsNullOrWhiteSpace(area) || Area(a).Equals(area, StringComparison.OrdinalIgnoreCase)));

    private static string Area(ControllerActionDescriptor acao)
        => acao.RouteValues.TryGetValue("area", out var area) ? area ?? string.Empty : string.Empty;

    private static string CamelCaseSpacing(string s)
    {
        // Sourced from https://stackoverflow.com/questions/4488969/split-a-string-by-capital-letters.
        var r = new Regex(@"
(?<=[A-Z])(?=[A-Z][a-z]) |
(?<=[^A-Z])(?=[A-Z]) |
(?<=[A-Za-z])(?=[^A-Za-z])",
RegexOptions.IgnorePatternWhitespace);

        return r.Replace(s, " ");
    }
}