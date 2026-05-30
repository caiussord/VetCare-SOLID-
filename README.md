# VetCare - Mapeamento da Entrega

Este documento aponta onde esta cada parte solicitada no trabalho.

## Parte 1 - Modelar aplicacoes com Domain-Driven Design

### Evidencias observadas (Ubiquitous Language, Entities, Value Objects, Repositories, Aggregate, Bounded Contexts, Domain Services, Factories, ACL)
- Entidades: src/VetCare.Domain/Entities
- Value Objects: src/VetCare.Domain/ValueObjects
- Repositorios: src/VetCare.Domain/Repositories
- Domain Services: src/VetCare.Domain/Services
- Factory: src/VetCare.Domain/Factories/ConsultaFactory.cs
- ACL: src/VetCare.Application/ACL/PagamentoAclService.cs

## Parte 2 - Aplicar conceitos de Orientacao a Objetos com C#

### Entrega: codigo-fonte em C# aderente ao DDD
- Solucao: VetCare.slnx
- Projetos:
- src/VetCare.Domain
- src/VetCare.Application
- src/VetCare.Infrastructure
- src/VetCare.API

### Evidencias OO (encapsulamento, abstracao, heranca, polimorfismo)
- Hierarquia de usuarios:
- src/VetCare.Domain/Users/Usuario.cs
- src/VetCare.Domain/Users/Veterinario.cs
- src/VetCare.Domain/Users/Recepcionista.cs
- src/VetCare.Domain/Users/Administrador.cs
- Encapsulamento e comportamento de dominio:
- src/VetCare.Domain/Entities/Pet.cs
- src/VetCare.Domain/Entities/Consulta.cs
- src/VetCare.Domain/Entities/Medicamento.cs

## Parte 3 - SOLID e GRASP

### Entrega: aplicacao de principios/padroes com destaque e explicacao
- Documento de evidencias: docs/Parte3_SOLID_GRASP.md

### Trechos comentados no codigo
- src/VetCare.Domain/Services/AgendamentoService.cs
- src/VetCare.Domain/Factories/ConsultaFactory.cs
- src/VetCare.Domain/Entities/Pet.cs

## Parte 4 - Testes unitarios e TDD

### Entrega: cenarios de testes e codigo-fonte dos testes
- tests/VetCare.Domain.Tests/ConsultaTests.cs
- tests/VetCare.Domain.Tests/EstoqueTests.cs
- tests/VetCare.Domain.Tests/FinanceiroTests.cs
- tests/VetCare.Domain.Tests/DomainCoverageTests.cs

### Entrega: relatorio de cobertura de testes do dominio
- tests/VetCare.Domain.Tests/TestResults/4b6e3ce6-7ab3-4470-8fce-803b776ff4db/coverage.cobertura.xml

### Resultado atual
- Testes: 27 aprovados, 0 falhas.
- Cobertura de linhas do dominio: 96,98%.
