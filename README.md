# UC00614 – Integrating Information Systems

Practical assessment for the UC00614 course (Integrar Sistemas de Informação) of the Técnico Especialista em Tecnologias e Programação de Sistemas de Informação programme at CINEL, by Álvaro Teixeira Monteiro.

The project shows how applications communicate through a REST API and XML files.

## Theme

ServiceTrack, a service request management system. Requests have a title, description, contact details, category, priority and status, plus creation, update and resolution dates.

## Structure

| Folder | Content | Status |
| --- | --- | --- |
| `Parte A` | REST API in ASP.NET Core with MySQL (GET, POST, PUT and DELETE) and a C# Windows Forms client that consumes it. The code lives in its own repositories (see below); this folder keeps the Swagger screenshots | Complete |
| `Parte B` | XML file with service requests, XPath expressions, and an HTML/JavaScript page that reads the XML and displays it in a table | Complete |
| `Parte C` | HTML/JavaScript page that consumes the Part A API, displays the data and exports it to an XML file | Pending |

The folder names follow the assignment (Part A, B and C).

## Part A repositories

The Part A code is maintained in two separate repositories, which continue to evolve:

- [ServiceTrack.API](https://github.com/alvaroteixeiramonteiro-dev/ServiceTrack.API): ASP.NET Core Web API with MySQL.
- [ServiceTrack.Client](https://github.com/alvaroteixeiramonteiro-dev/ServiceTrack.Client): Windows Forms client that consumes the API.

The copy of the code as submitted for this assessment is kept in the history of this repository, at [commit `1594a40`](https://github.com/alvaroteixeiramonteiro-dev/UC00614-Integrar-Sistemas-de-Informacao-ProjetoFinal/tree/1594a40/Parte%20A).
