# UC00614 – Integrating Information Systems

Practical assessment for the UC00614 course (Integrar Sistemas de Informação) of the Técnico Especialista em Tecnologias e Programação de Sistemas de Informação programme at CINEL, by Álvaro Teixeira Monteiro.

The project shows how applications communicate through a REST API and XML files.

## Theme

ServiceTrack, a service request management system. Requests have a title, description, contact details, category, priority and status, plus creation, update and resolution dates.

## Structure

| Folder | Content | Status |
| --- | --- | --- |
| `Parte A` | REST API in ASP.NET Core with MySQL (GET, POST, PUT and DELETE) and a C# Windows Forms client that consumes it | Complete |
| `Parte B` | XML file with service requests, XPath expressions, and an HTML/JavaScript page that reads the XML and displays it in a table | Complete |
| `Parte C` | HTML/JavaScript page that consumes the Part A API, displays the data and exports it to an XML file | Complete |

The folder names follow the assignment (Part A, B and C).

### Part C: HTML + JavaScript client (optional)

A web page that consumes the ServiceTrack API from Part A using `fetch`
and displays the requests in a table. It also includes an "Export to XML"
button that builds an XML document from the loaded data and downloads it
as `pedidos_exportados.xml`, using the same structure as the Part B file,
so the same XPath expressions work on both. This demonstrates integration
between systems: database, REST API, web client and XML.
