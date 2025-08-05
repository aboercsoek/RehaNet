---
tags:
  - permanentNotiz
  - inBearbeitung
erstellungsdatum: 2025-08-05 07:57:20
---
[letzte-Änderung:: `=dateformat(this.file.mtime, "yyyy-MM-dd HH:mm:ss")`]
**Links**: [[]] : [[]]
# RehaNet - Agiler Projektleitfaden

**Zusammenfassung der Phasen**
1. **Phase 0: Die strategische Vorbereitung** - Bevor der erste Code geschrieben wird, schaffen wir die Vision und die Grundlage.
2. **Phase 1: Der agile Entwicklungsprozess (Scrum)** - Der wiederkehrende Zyklus der eigentlichen Entwicklung.
3. **Phase 2: Die Werkzeuge (Azure DevOps)** - Wie der Prozess im Tool abgebildet wird.
## Phase 0: Die strategische Vorbereitung (Vor dem ersten Sprint)
Diese Phase ist entscheidend, um dem gesamten Projekt eine Richtung zu geben. Sie wird in der Praxis oft als "Sprint 0" bezeichnet. Hier legen Sie als Product Owner (in diesem Fall der Ausbilder) die Grundlagen fest. Die Teilnehmer können hier bereits aktiv bei der Ausformulierung mitwirken.
Zu erstellende Dokumente in dieser Phase:
#### 1. Product Vision
##### Was ist das?
Die Product Vision ist das übergeordnete Ziel und der **Leitstern des gesamten Projekts**. Sie ist ein kurzes, inspirierendes Statement, das beschreibt, welche positive Veränderung das Produkt in der Zukunft bewirken soll. Sie beantwortet die fundamentale Frage: **„Warum machen wir das alles?“**
Man kann sie sich als den **Kompass für das gesamte Team** vorstellen. Egal wie stürmisch es wird oder wie viele Detailentscheidungen getroffen werden müssen, ein Blick auf die Vision zeigt immer die richtige Richtung an.
Eine gute Product Vision ist:
- **Kurz und einprägsam:** Jeder im Team sollte sie im Schlaf aufsagen können.
- **Inspirierend und motivierend:** Sie stiftet einen höheren Sinn und verbindet die tägliche Arbeit mit einem erstrebenswerten Ziel.
- **Umfassend:** Sie gibt dem gesamten Projekt einen Rahmen.
- **Stabil:** Sie ändert sich nicht von Sprint zu Sprint, sondern bietet langfristige Orientierung.

Ihre Hauptaufgabe ist es, alle Beteiligten zu einen, die Entscheidungsfindung zu erleichtern (indem man fragt: "Bringt uns diese Funktion unserer Vision näher?") und das Team intrinsisch zu motivieren.
##### Was steht drin?
Die Vision selbst ist oft nur ein Satz. Um dorthin zu gelangen, verwendet man häufig eine Vorlage, die hilft, alle wichtigen Aspekte zu durchdenken. Eine der bekanntesten und praktischsten Vorlagen ist das Format von Geoffrey Moore, das sich hervorragend für Ihr Projekt eignet.
**Die Vorlage (Template):**
- **Für** [die Zielgruppe]
- **deren** [Problem oder Bedürfnis]
- **ist** [Produktname] **ein(e)** [Produktkategorie]
- **welche(s)** [der Hauptnutzen, das Versprechen]
- **Im Gegensatz zu** [der Alternative, dem heutigen Zustand]
- **bietet unser Produkt** [der entscheidende Vorteil, die Differenzierung].

**Konkretes, ausgefülltes Beispiel für Ihr Intranet-Projekt:**
Für Teilnehmer, Ausbilder und die Verwaltung der Rehaeinrichtung,
deren Bedürfnis nach einer zentralen, digitalen Anlaufstelle für Information, Organisation und Austausch aktuell nicht gedeckt ist,
ist das „RehaNet“ eine modulare Web-Anwendung,
welche den Arbeits- und Lernalltag vereinfacht und die Gemeinschaft stärkt.
Im Gegensatz zu fragmentierten Informationen auf Papier, per E-Mail und am Schwarzen Brett
bietet unser Produkt eine einzige, integrierte und jederzeit zugängliche digitale Heimat für alle Belange der Ausbildung.
Aus diesem ausgearbeiteten Statement kann dann der finale, prägnante Visions-Satz abgeleitet werden, z.B.:
**„RehaNet: Die digitale Heimat, die unsere Ausbildungsgemeinschaft verbindet und den Alltag vereinfacht.“**
##### Wer erstellt es?
Die Schaffung der Product Vision ist ein kollaborativer Akt, der von einer Person geleitet wird.
- **Hauptverantwortung (Federführung):** Der **Product Owner (PO)** ist der Hüter und Verfechter der Vision. In unserem Fall ist das **der Ausbilder (bzw. Berufstrainer)**. Der Product Owner ist dafür verantwortlich, den Prozess zur Erstellung der Vision zu moderieren und sicherzustellen, dass am Ende eine klare, von allen getragene Vision existiert.
- **Entstehungsprozess (Kollaboration):** Die Vision wird nicht vom Product Owner alleine im stillen Kämmerlein entwickelt und dem Team "diktiert". Sie entsteht idealerweise in einem gemeinsamen **Workshop** zu Beginn der Phase 0. An diesem Workshop nehmen teil:
- **Das gesamte Scrum-Team:** Also der Product Owner, das Entwicklungs-Team (die Teilnehmer) und der Scrum Master. Die frühe Einbindung der Teilnehmer ist entscheidend, damit sie sich mit dem Ziel identifizieren und ein Gefühl der Mitverantwortung (Ownership) entwickeln.
- **Wichtige Stakeholder:** Vertreter der Einrichtungsleitung, der Verwaltung oder andere Ausbilder. Ihr Input ist essenziell, um sicherzustellen, dass die Vision mit den Zielen der gesamten Organisation übereinstimmt und ihr "Buy-in" gesichert ist.

Der Product Owner moderiert diesen Prozess, sammelt alle Ideen und Perspektiven und hilft der Gruppe dabei, diese zu einer gemeinsamen, schlagkräftigen Vision zu verdichten, hinter der alle stehen können.
#### 2. User Personas
##### Was ist das?
User Personas sind **fiktive, aber realistische Steckbriefe von typischen Nutzern** des Produkts. Sie sind Archetypen, die eine ganze Nutzergruppe mit ähnlichen Zielen, Bedürfnissen und Verhaltensweisen repräsentieren. Man kann sie sich wie die **Hauptcharaktere in einem Roman** vorstellen: Anstatt eine anonyme Software für "irgendwelche Benutzer" zu entwickeln, erschafft das Team eine Lösung für "Timo", "Sabine" und "Markus".
Der Hauptzweck von Personas ist es, **Empathie zu schaffen**. Sie zwingen das Entwicklungs-Team (die Teilnehmer), sich aus der reinen Feature-Perspektive zu lösen und sich stattdessen zu fragen:
- "Wie würde Timo diese Funktion nutzen?"
- "Was würde Sabine an diesem Design frustrieren?"
- "Lösen wir damit wirklich das Problem von Markus?"

Personas sind ein mächtiges Werkzeug, um Design-Entscheidungen zu treffen, Features zu priorisieren und bessere User Stories zu schreiben, da sie dem "Als <**Rolle**>" in der Story ein Gesicht geben.
##### Was steht drin?
Ein guter Persona-Steckbrief ist kurz, prägnant und visuell ansprechend. Er enthält alle Informationen, die notwendig sind, um sich in die Person hineinzuversetzen.
**Typische Inhalte eines Persona-Steckbriefs:**
- **Name und Foto:** Ein einprägsamer, alliterativer Name (z.B. Timo Teilnehmer) und ein Stockfoto helfen enorm, die Persona als "echte" Person wahrzunehmen.
- **Rolle und demografische Daten:** Eine kurze Beschreibung der Rolle in der Einrichtung (z.B. "Teilnehmer im 1. Ausbildungsjahr", "Ausbilderin & Fachbereichsleitung"), Alter und vielleicht ein kurzer Satz zur Hintergrundgeschichte.
- **Ziele (Goals):** Dies ist der wichtigste Abschnitt. Was möchte diese Person mit dem Intranet erreichen? Was sind ihre übergeordneten Ziele im Arbeitsalltag?
- **Bedürfnisse & Frustrationen (Needs & Frustrations):** Was braucht die Person, um ihre Ziele zu erreichen? Was sind ihre aktuellen Probleme und Ärgernisse (z.B. mit der Zettelwirtschaft, den E-Mail-Fluten)?
- **Technische Kenntnisse:** Wie versiert ist die Person im Umgang mit digitalen Medien? (z.B. eine Skala: Gering / Mittel / Hoch). Dies beeinflusst das Design der Benutzeroberfläche.
- **Ein prägnantes Zitat:** Ein kurzer Satz, der die wichtigste Einstellung oder das Hauptbedürfnis der Persona auf den Punkt bringt.

**Konkrete Kurz-Beispiele für Ihr Projekt:**

| |**Timo Teilnehmer**|**Sabine Ausbilderin**|
|---|---|---|
|**Foto**|(Bild eines jungen Mannes, ca. 22)|(Bild einer Frau, ca. 45)|
|**Rolle**|Teilnehmer, Fachinformatik Anwendungsentwicklung, 1. Jahr|Ausbilderin .NET, seit 8 Jahren in der Einrichtung|
|**Ziele**|- Klarheit über meinen Tagesablauf bekommen  <br>- Lernmaterialien schnell finden  <br>- Mit anderen Teilnehmern in Kontakt bleiben|- Meinen Teilnehmern schnell und zuverlässig Infos zukommen lassen  <br>- Den Überblick über alle Termine und Raumbelegungen behalten  <br>- Verwaltungsaufwand minimieren, um mehr Zeit für die Ausbildung zu haben|
|**Frustrationen**|"Ich verpasse manchmal wichtige Infos, weil sie an drei verschiedenen Orten hängen."|"Ich muss dieselbe Information an 10 Leute per E-Mail schicken und weiß nie, ob es alle gelesen haben."|
|**Tech-Kenntnisse**|Hoch (Digital Native)|Mittel (Routinierte PC-Anwenderin)|
|**Zitat**|_"Ich will einfach nur auf mein Handy schauen und wissen, was heute ansteht."_|_"Ich brauche ein Werkzeug, das mir Arbeit abnimmt, nicht noch mehr Arbeit macht."_|
##### Wer erstellt es?
Die Erstellung von Personas ist ein kreativer und kollaborativer Prozess.
- **Hauptverantwortung / Moderation:** Oft liegt die Federführung beim **Product Owner (also Ihnen als Ausbilder)**, da die Personas die Zielgruppe des Produkts definieren. In größeren Teams wäre hier auch ein UX/UI-Designer stark involviert. Die Hauptaufgabe ist es, den Erstellungsprozess zu moderieren und sicherzustellen, dass die Personas im Alltag auch genutzt werden.
- **Entstehungsprozess (Kollaboration):** Personas werden niemals von einer Person allein erstellt. Sie entstehen in einem **gemeinsamen Workshop**.

- **Teilnehmer des Workshops:**
- **Das gesamte Scrum-Team:** Wenn die Entwickler (Ihre Teilnehmer) die Personas mitgestalten, fühlen sie sich ihnen verbunden und die Wahrscheinlichkeit steigt, dass sie diese bei ihrer täglichen Arbeit berücksichtigen.
- **Fachexperten & echte Nutzer:** Laden Sie andere Ausbilder, Verwaltungsmitarbeiter oder eine kleine Gruppe von anderen Teilnehmern ein. Deren reale Erfahrungen und Anekdoten sind Gold wert, um die Personas mit Leben zu füllen.

- **Datengrundlage:** Wichtig ist (und das ist eine wertvolle Lektion für die Auszubildenden), dass Personas nicht rein ausgedacht werden. Sie sollten auf echten Daten und Beobachtungen basieren. In Ihrem Kontext können das sein:

- **Kurze Interviews:** Ihre Teilnehmer interviewen 2-3 andere Ausbilder oder Teilnehmer zu deren Arbeitsalltag.
- **Beobachtungen:** Wie werden Informationen heute geteilt und gesucht?
- **Eine einfache Umfrage:** z.B. über die genutzten Kommunikationskanäle.

Die Ergebnisse aus dieser Recherche fließen dann in den Workshop ein, um die fiktiven, aber realistischen und glaubwürdigen Personas zu erschaffen.
#### 3. Product Roadmap
##### Was ist das?
Eine Product Roadmap ist ein **strategischer, visueller Plan**, der die Vision und die Entwicklungsrichtung eines Produkts über einen längeren Zeitraum kommuniziert. Man kann sie sich am besten als **die Landkarte für eine lange Reise** vorstellen:
- Die **Product Vision** ist das Endziel der Reise (z.B. "Ankunft in Rom").
- Die **Product Roadmap** zeigt die Haupt-Etappen und wichtigsten Städte, die man auf dem Weg dorthin durchqueren wird (z.B. 1. Etappe: München, 2. Etappe: Bologna), aber nicht jede einzelne Abbiegung.

Sie ist das Bindeglied zwischen der übergeordneten Vision und dem detaillierten Product Backlog. Der wichtigste Unterschied ist:
- **Roadmap (strategisch):** Zeigt das **„Warum“** und das grobe **„Wann“** von großen Initiativen (Outcomes).
- **Backlog (taktisch):** Listet das detaillierte **„Was“** in Form von User Stories auf (Outputs).

Die Roadmap ist kein starrer Lieferplan mit fixen Deadlines, sondern eine Absichtserklärung, die sich an neue Erkenntnisse anpassen kann und soll. Ihr Hauptzweck ist es, alle Beteiligten (Team, Management, Stakeholder) auf einen gemeinsamen Kurs auszurichten.
##### Was steht drin?
Eine gute und moderne Product Roadmap konzentriert sich auf Ziele und Ergebnisse (Outcomes) anstatt nur auf Funktionen (Outputs). Sie enthält typischerweise folgende Elemente:
**1. Zeitliche Dimension:**
- Die Zeitachse ist bewusst grob gehalten, um Flexibilität zu wahren. Gängige Formate sind:
- **Quartale:** Q3 2025, Q4 2025, Q1 2026
- **Zustände:** Jetzt (Now), Als Nächstes (Next), Später (Later)
- Dies vermeidet den Eindruck von in Stein gemeißelten Deadlines.

**2. Themen oder Epics (Die "Reise-Etappen"):**
- Dies sind die großen, zusammenhängenden Funktionsblöcke, die einen signifikanten Wert für den Benutzer liefern. Für Ihr Intranet-Projekt wären das zum Beispiel:
- Basisfunktionen & Benutzerverwaltung
- Kommunikationsplattform (Schwarzes Brett & News)
- Wissens- & Ressourcenmanagement (Bibliothek & Dokumentenablage)
- Organisations-Tools (Kalender & Raumbuchung)

**3. Ziele & Ergebnisse (Outcomes):**
- Zu jedem Thema wird das angestrebte Ziel beschrieben. Dies beantwortet die Frage: "Welches Problem für den Benutzer lösen wir damit?"
- **Beispiel für "Bibliotheksverwaltung":** _Ziel: "Teilnehmer können selbstständig und digital Lehrmaterialien ausleihen, was den Verwaltungsaufwand für Ausbilder reduziert."_
- **Beispiel für "Schwarzes Brett":** _Ziel: "Wichtige Informationen sind für alle Teilnehmer zentral, transparent und jederzeit zugänglich."_

**4. Zielgruppen / Personas (Optional, aber empfohlen):**
- Welche Benutzergruppe (Persona) profitiert am meisten von diesem Thema? Dies schafft eine direkte Verbindung zu den Bedürfnissen der Anwender.

**5. Status / Vertrauen (Optional für Fortgeschrittene):**
- Manchmal wird der Status (z.B. In Planung, In Entwicklung) oder ein Vertrauenslevel (Sicher, Wahrscheinlich, Spekulativ) hinzugefügt, um die Erwartungen der Stakeholder zu steuern.

**Beispiel-Visualisierung (vereinfacht):**

| |**Q3 2025**|**Q4 2025**|**Q1 2026**|
|---|---|---|---|
|**Ziel**|Sichere & personalisierte Basis schaffen|Kommunikation & Info-Fluss verbessern|Organisation & Kollaboration vereinfachen|
|**Thema**|Benutzerverwaltung & Rollenkonzept|Interaktives Schwarzes Brett\Whiteboard|Bibliotheksverwaltung|
|**Für**|Alle Personas|Teilnehmer, Ausbilder|Teilnehmer, Ausbilder|
##### Wer erstellt es?
Die Verantwortung für die Product Roadmap ist sehr klar definiert, erfordert aber den Input von vielen Seiten.
- **Hauptverantwortung (Federführung):** Die Erstellung und Pflege der Product Roadmap liegt eindeutig und alleinig in der Verantwortung des **Product Owners (PO)**. In diesem Fall ist das **der Ausbilder**. Der PO besitzt die Produktvision und muss die strategische Richtung vorgeben. Er oder sie priorisiert die Themen basierend auf dem Wert für den Nutzer und die Organisation.
- **Wichtige Input-Geber:** Der Product Owner erstellt die Roadmap nicht isoliert, sondern synthetisiert Informationen aus verschiedenen Quellen:
- **Stakeholder:** Die Leitung der Rehaeinrichtung und andere Ausbilder liefern die übergeordneten Geschäfts- und Organisationsziele. Was ist der Einrichtung strategisch wichtig?
- **Das Entwicklungs-Team (die Teilnehmer):** Das Team gibt entscheidenden Input zur technischen Machbarkeit, zu Abhängigkeiten zwischen Themen und zu groben Aufwandsschätzungen. ("Eine Bibliotheksverwaltung ist komplex, das schaffen wir nicht in zwei Sprints. Das ist eher ein Thema für ein ganzes Quartal.")
- **Benutzer:** Direktes Feedback von Teilnehmern und Ausbildern (durch Gespräche, Umfragen, Beobachtung) ist die wichtigste Quelle, um echte Probleme und Bedürfnisse zu identifizieren.

Der Product Owner ist also der "Dirigent", der die Wünsche der Stakeholder, die Bedürfnisse der Nutzer und die Einschätzungen des Teams zu einem stimmigen und zukunftsorientierten Plan zusammenführt.
#### 4. Das Technik-Konzept / Der Tech-Stack
##### Was ist das?
Das Technik-Konzept ist ein zentrales, grundlegendes Dokument, das die technologi­sche Basis für das gesamte RehaNet-Softwareprojekt definiert und beschreibt. Man kann es sich wie den **Bauplan und die Materialliste für ein Haus** vorstellen: Bevor der erste Stein gesetzt wird, legt es fest, welche Materialien (Technologien, Programmiersprachen, Frameworks) verwendet werden und nach welchen architektonischen Prinzipien das Haus (die Anwendung) gebaut wird.
Es ist ein **"lebendes Dokument"**, das zu Beginn des Projekts in der Phase 0 erstellt wird. Es dient dazu:
- **Konsistenz sicherzustellen:** Alle Entwickler (Teilnehmer) arbeiten mit den gleichen Werkzeugen und nach den gleichen Regeln.
- **Entscheidungen zu leiten:** Bei neuen Anforderungen bietet es eine klare Leitlinie für die technische Umsetzung.
- **Onboarding zu erleichtern:** Neue Teammitglieder können sich schnell einen Überblick über die technische Landschaft verschaffen.
##### Was steht drin?
Das Dokument enthält eine detaillierte Liste aller relevanten Technologien, Werkzeuge und Architektur-Entscheidungen, die für RehaNet getroffen wurden. Die Struktur unterteilt dies in logische Bereiche:
**1. Architektur-Prinzipien:**
- **Architektur-Stil:** Die Anwendung folgt einer klaren **N-Tier-Architektur**, um Verantwortlichkeiten sauber zu trennen1.
- **Design-Prinzipien:**
    - **Domain-Driven Design (DDD):** Die Software ist in fachliche Bereiche (Bounded Contexts) wie Benutzerverwaltung, Bibliothek oder Whiteboard gegliedert, um die Komplexität zu beherrschen und die Geschäftslogik abzubilden.
    - **Event-Driven Architecture (EDA):** Das System nutzt Events zur losen Kopplung der Module, was die Wartbarkeit und Erweiterbarkeit verbessert.
- **Namenskonventionen:** Es gelten einheitliche Regeln für die Benennung von Variablen, Klassen, Projekten und Dateien, um die Lesbarkeit des Codes zu erhöhen.

**2. Frontend-Technologien (Blazor):**
- **Framework:** **Blazor (Hybrid-Modell)**.
    - **Blazor Server:** Für sichere Operationen und komplexe Geschäftslogik.
    - **Blazor WebAssembly:** Für hoch-interaktive Komponenten wie das Whiteboard.
- **Programmiersprache:** **C#**.
- **UI-Komponentenbibliothek:** **Bootstrap / Tailwind CSS** für ein einheitliches und responsives Design.
- **Real-time Kommunikation:** **SignalR** wird für die Echtzeit-Synchronisation im kollaborativen Whiteboard genutzt.

**3. Backend-Technologien (.NET):**
- **Framework:** **.NET 8+**.
- **Programmiersprache:** **C#**.
- **Web-API-Framework:** **ASP.NET Core Web API**, unter Einsatz von klassischen Controllern und Minimal APIs.
- **Authentifizierung & Autorisierung:** Die Absicherung erfolgt durch **ASP.NET Core Identity** in Kombination mit **JWT Tokens** und einer flexiblen, **Policy-basierten Autorisierung**.

**4. Datenbank:**
- **Datenbanksystem:** **Microsoft SQL Server** (je nach Bedarf Express oder Standard).
- **Object-Relational Mapper (ORM):** **Entity Framework Core** wird für den Datenbankzugriff verwendet.
- **Migrationsstrategie:** Datenbankänderungen werden versioniert und nachverfolgt durch **EF Core Migrations**.

**5. Infrastruktur & Hosting (DevOps):**
- **Cloud-Plattform:** **Microsoft Azure**.
- **Hosting-Dienste:** Die Anwendung wird auf dem **Azure App Service** gehostet, die Datenbank in **Azure SQL**.
- **CI/CD (Continuous Integration/Deployment):** **Azure Pipelines** oder **GitHub Actions** automatisieren das Bauen, Testen und Bereitstellen der Anwendung. Das Deployment erfolgt **Container-basiert mit Docker**.

**6. Testing:**
- **Frontend-Testframeworks:**
    - Unit-/Komponententests: **bUnit**, **Jasmine** und **Karma**.
    - End-to-End-Tests (E2E): **Playwright** oder **Cypress**
- **Backend-Testframeworks:**
    - Unit-Tests: **xUnit** oder **NUnit** mit Mocking-Frameworks wie **Moq**.

**7. Begründungen (Sehr wichtig für den Lerneffekt):**
- Zu den wichtigsten Entscheidungen wird eine kurze Begründung dokumentiert. Zum Beispiel: Warum wurde ein hybrides Blazor-Modell statt eines reinen JavaScript-Frameworks gewählt? Oder: Welche Vorteile bietet Domain-Driven Design für dieses Projekt? Dies fördert das Verständnis für technische Abwägungen und bereitet auf reale Entscheidungsprozesse in der Softwareentwicklung vor.
##### Wer erstellt es?
Die Verantwortung ist in der Regel aufgeteilt, aber es gibt eine klare Federführung.
- **Hauptverantwortung (Federführung):** In Ihrem Ausbildungskontext liegt die Hauptverantwortung bei Ihnen als **Ausbilder oder technisch verantwortliche Person**. Sie treffen die endgültige Entscheidung, da Sie die didaktischen und technischen Anforderungen am besten überblicken. In einem Unternehmen wäre dies die Rolle des Solution Architects oder Lead Developers.
- **Mitarbeit (Kollaboration):** Das Dokument sollte nicht im "stillen Kämmerlein" entstehen. Die **Einbeziehung der Teilnehmer (des Entwicklungs-Teams)** ist für den Lerneffekt entscheidend. Dies kann auf verschiedene Weisen geschehen:
- **Recherche-Aufgaben:** Geben Sie den Teilnehmern den Auftrag, die Vor- und Nachteile von zwei alternativen Technologien (z.B. zwei verschiedene UI-Bibliotheken) zu recherchieren und im Team vorzustellen.
- **Diskussionsrunden:** Diskutieren Sie Entscheidungen im Team. Auch wenn Sie als Ausbilder das letzte Wort haben, lernen die Teilnehmer durch die Argumentation und den Austausch von Perspektiven.
- **Gemeinsames Schreiben:** Formulieren Sie Teile des Dokuments gemeinsam im Wiki, um sicherzustellen, dass die Inhalte für alle verständlich sind.
- **Abstimmung:** Gegebenenfalls muss eine Abstimmung mit externen Stellen erfolgen, z.B. mit der IT-Abteilung der Rehaeinrichtung, falls es bereits bestehende technische Vorgaben oder Infrastruktur gibt.
#### 5. Initiales Product Backlog
##### Was ist das?
Das Product Backlog ist die **einzige, maßgebliche Quelle der Wahrheit** (Single Source of Truth) für alle Anforderungen an das Produkt. Man kann es sich als die **dynamische To-do-Liste für das gesamte Projekt** oder als das zentrale Auftragsbuch vorstellen. Es ist eine geordnete Liste von allem, was bekannt ist und für das Produkt benötigt wird, um die Product Vision zu erreichen.
Die wichtigsten Eigenschaften des Product Backlogs sind:
- **Es ist lebendig:** Es ist niemals vollständig oder "fertig". Es wird kontinuierlich durch Feedback und neue Erkenntnisse angepasst. Items werden hinzugefügt, entfernt, umsortiert und detaillierter beschrieben.
- **Es ist priorisiert:** Dies ist seine entscheidende Eigenschaft. Die wichtigsten und wertvollsten Einträge stehen ganz oben. Das Team arbeitet die Liste von oben nach unten ab.
- **Es ist eine einzige Liste:** Es gibt keine Neben-Listen. Alle Wünsche und Anforderungen von allen Stakeholdern landen zur Priorisierung durch den Product Owner in diesem einen Backlog.

Das **initiale** Product Backlog ist die **erste Version dieser Liste**, die in der Phase 0 erstellt wird. Es enthält genügend vorbereitete Einträge, damit das Team die ersten Sprints sinnvoll planen und mit der Entwicklung beginnen kann.
##### Was steht drin?
Das Product Backlog enthält verschiedene Arten von Einträgen, die sogenannten **Product Backlog Items (PBIs)**. Die häufigsten sind:
###### 1. User Stories (Benutzeranforderungen)
- Dies sind die häufigsten und wichtigsten Einträge. Sie beschreiben eine Funktionalität aus der Sicht des Nutzers und folgen dem bekannten Format:  
    **Als**
- **Beispiel aus Ihrem Projekt (vom Epic zur Story):**

- **Epic (großes Thema):** Benutzerverwaltung
- **User Story 1:** "Als Administrator möchte ich neue Benutzer anlegen können, um Teilnehmern Zugang zum System zu geben."
- **User Story 2:** "Als Benutzer möchte ich mein Passwort zurücksetzen können, wenn ich es vergessen habe, um wieder Zugriff auf mein Konto zu erlangen."
- **User Story 3:** "Als neuer Benutzer möchte ich nach der ersten Anmeldung gezwungen werden, mein Passwort zu ändern, um die Sicherheit meines Kontos zu gewährleisten."
###### 2. Technische Stories (Enabler Stories)
- Nicht jede Arbeit liefert einen direkten, sichtbaren Nutzen für den Endanwender, ist aber technisch notwendig.
- **Beispiel:** "Als Entwickler möchte ich eine CI/CD-Pipeline für das Backend einrichten, um neue Versionen automatisch bauen und testen zu können."
###### 3. Bugs (Fehler)
- Fehler, die in bereits ausgelieferten Funktionen gefunden werden, werden ebenfalls als Items ins Product Backlog aufgenommen und vom Product Owner priorisiert.
- **Beispiel:** "Der 'Passwort-vergessen'-Link auf der Login-Seite funktioniert nicht im Firefox-Browser."
###### 4. Spikes (Wissensaneignung)
- Eine zeitlich begrenzte Recherche-Aufgabe, um technisches oder fachliches Wissen aufzubauen und Unsicherheiten zu reduzieren.
- **Beispiel:** "Untersuchen, wie man eine Zwei-Faktor-Authentisierung mit Azure AD am besten in einer .NET 8 Web-API integriert (max. 4 Stunden)."
###### Jedes Product Backlog Item sollte zudem folgende Attribute haben
- **Beschreibung:** Die User Story oder die Aufgabenbeschreibung.
- **Priorität:** Die Position in der Liste.
- **Aufwandsschätzung:** Eine grobe Schätzung des Aufwands durch das Entwicklungs-Team (z.B. in Story Points).
- **Akzeptanzkriterien:** Eine konkrete Checkliste, die erfüllt sein muss, damit die Story als "fertig" gilt.

- **Beispiel Akzeptanzkriterien für Story 1:**
- _Wenn_ ich als Admin die Benutzerliste öffne, _dann_ sehe ich einen "Neuen Benutzer anlegen"-Button.
- _Wenn_ ich den Button klicke, _dann_ öffnet sich ein Formular mit den Feldern Vorname, Nachname, E-Mail und Rolle.
- _Wenn_ ich das Formular ausfülle und speichere, _dann_ wird der neue Benutzer in der Datenbank angelegt.
- _Dann_ erhält der neue Benutzer eine Willkommens-E-Mail mit einem initialen Passwort.
##### Wer erstellt es?
Die Verantwortung für das Product Backlog ist klar verteilt und ein Paradebeispiel für die Zusammenarbeit in Scrum.
- **Hauptverantwortung für Inhalt & Priorisierung:** Alleiniger und ausschließlicher Verantwortlicher für das Product Backlog ist der **Product Owner (PO)** – also **Sie als Ausbilder**.
- Er/Sie entscheidet, **was** in das Backlog aufgenommen wird.
- Er/Sie entscheidet über die **Reihenfolge (Priorität)** der Einträge.
- Niemand sonst darf das Team anweisen, an etwas zu arbeiten, das nicht vom Product Owner priorisiert wurde. Diese Autorität ist für das Funktionieren von Scrum essenziell.

- **Erstellung, Detaillierung und Schätzung (Kollaboration):** Obwohl der PO das Backlog "besitzt", wird es gemeinsam mit dem Team gepflegt und verfeinert.

- **Das Entwicklungs-Team (die Teilnehmer):**
- Bricht große Stories in kleinere herunter.
- Stellt klärende Fragen, um die Anforderungen zu verstehen.
- Identifiziert technische Abhängigkeiten und schlägt technische Stories vor.
- **Ist allein verantwortlich für die Aufwandsschätzung.** Der PO darf niemals eine Schätzung vorgeben.

- **Stakeholder und Benutzer:** Liefern die ursprünglichen Ideen, Wünsche und das Feedback, die zu neuen Einträgen im Backlog führen.

Dieser kontinuierliche Prozess der Pflege wird **"Backlog Refinement"** (früher "Grooming") genannt. In regelmäßigen Terminen besprechen PO und Entwicklungs-Team die obersten Einträge des Backlogs, um sicherzustellen, dass diese für einen der nächsten Sprints "bereit" (ready) sind. Dies ist ein zentraler Lernprozess für Ihre Teilnehmer.
#### 6. Definition of Done (DoD)
##### Was ist das?
Die Definition of Done (DoD) ist eine **gemeinsame, formale Checkliste**, die vom gesamten Scrum-Team verwendet wird, um zu bestimmen, wann eine User Story oder ein anderes Product Backlog Item (PBI) vollständig abgeschlossen und potenziell auslieferbar ist.
Man kann sie sich als den **"Qualitäts-TÜV für Software"** oder die **"Checkliste vor dem Abflug eines Flugzeugs"** vorstellen. Sie stellt sicher, dass jedes Stück Arbeit, das als "fertig" deklariert wird, einen einheitlichen, vorab vereinbarten Qualitätsstandard erfüllt.
Der Hauptzweck der DoD ist es:
- **Transparenz zu schaffen:** Jeder – vom Entwickler über den Product Owner bis zum Stakeholder – hat exakt das gleiche Verständnis davon, was "fertig" bedeutet. Dies eliminiert die typische "Es ist fertig, aber..."-Situation.
- **Qualität einzubauen:** Sie verankert Qualität als festen Bestandteil des Entwicklungsprozesses, nicht als nachträglichen Schritt.
- **Die Planung zu verbessern:** Das Team schätzt den Aufwand, um ein PBI gemäß der DoD fertigzustellen. Dies führt zu realistischeren Prognosen.

Sie ist das gemeinsame Qualitätsversprechen des Teams für jedes einzelne Inkrement des Produkts.
##### Was steht drin?
Die DoD ist eine konkrete Liste von Kriterien. Der Inhalt kann variieren und sollte sich mit der Zeit und der Reife des Teams weiterentwickeln. Eine gute DoD für Ihr Projekt könnte schrittweise wachsen.
**Beispiel einer evolutionären Checkliste für Ihr Projekt:**
**Stufe 1: Basis (Für die ersten Sprints)**
- ☐ Der Code ist geschrieben und entspricht den grundlegenden Code-Konventionen.
- ☐ Der Code wurde erfolgreich kompiliert/gebaut (build erfolgreich).
- ☐ Der Code ist im Git-Repository in einem Feature-Branch eingecheckt.

**Stufe 2: Erweitert (Wenn das Team sicherer wird)**
- ☐ Alle Kriterien aus Stufe 1 sind erfüllt.
- ☐ **Unit-Tests** sind für die neue Logik geschrieben und alle Tests laufen erfolgreich durch.
- ☐ Ein **Code Review** durch mindestens einen anderen Teilnehmer wurde durchgeführt (z.B. über einen Pull Request in Azure Repos).
- ☐ Alle Anmerkungen aus dem Review wurden eingearbeitet.

**Stufe 3: Professionell (Ziel für ein reifes Team)**
- ☐ Alle Kriterien aus Stufe 2 sind erfüllt.
- ☐ Alle **Akzeptanzkriterien** der User Story sind nachweislich erfüllt.
- ☐ Die Funktionalität wurde auf einer **Testumgebung** (Staging) erfolgreich bereitgestellt (Deployment).
- ☐ Die Funktionalität wurde vom **Product Owner (Ihnen)** abgenommen und für gut befunden.
- ☐ Notwendige **Benutzer- oder technische Dokumentation** im Wiki wurde aktualisiert.

Diese Checkliste wird für _jede einzelne User Story_ am Ende des Entwicklungsprozesses durchgegangen. Erst wenn alle Haken gesetzt sind, wird die Story im Sprint als "Done" markiert.
##### Wer erstellt es?
Dies ist ein entscheidender Punkt in Scrum und eine wichtige Lektion für Ihre Auszubildenden.
- **Hauptverantwortung / Urheberschaft:** Die Definition of Done wird vom **Entwicklungs-Team (den Teilnehmern)** erstellt und verantwortet. Es ist _ihr_ Plan, wie sie qualitativ hochwertige Software liefern. Sie sind die Experten, die am besten wissen, welche Schritte notwendig sind, um ein stabiles Produkt zu gewährleisten.
- **Der Entstehungsprozess (Kollaboration):**
- Die erste Version der DoD wird in einem **gemeinsamen Workshop** in der Phase 0 erstellt.
- An diesem Workshop nehmen teil:

- **Das Entwicklungs-Team:** Es schlägt die Kriterien vor, diskutiert sie und einigt sich darauf.
- **Der Product Owner (Sie als Ausbilder):** Sie nehmen teil, um die Kriterien zu verstehen und sicherzustellen, dass sie den Qualitätsanforderungen der Organisation entsprechen. Sie können eine strengere DoD einfordern, aber Sie können sie nicht diktieren.
- **Der Scrum Master:** Moderiert den Workshop, um sicherzustellen, dass eine Einigung erzielt wird, die vom gesamten Team getragen wird.

- **Pflege und Weiterentwicklung:** Die DoD ist ein **lebendiges Dokument**. Ein perfekter Ort, um sie anzupassen, ist die **Sprint Retrospektive**. Wenn das Team feststellt, dass es wiederholt Probleme mit einer bestimmten Art von Fehlern gibt, kann es beschließen, die DoD zu verschärfen, um dieses Problem in Zukunft zu vermeiden (z.B. "Wir fügen hinzu: 'Funktionalität wurde in Chrome UND Firefox getestet'"). Dies ist ein zentraler Mechanismus für die kontinuierliche Prozessverbesserung.
## Phase 1: Der agile Entwicklungsprozess (Scrum in der Praxis)
Nach der Vorbereitung startet der iterative Prozess. Ein **Sprint** ist ein fester Zeitrahmen (z.B. 2 Wochen), in dem ein potenziell auslieferbares Produktinkrement erstellt wird.
### Die Rollen im Ausbildungskontext
- **Product Owner (PO):** Sie als Ausbilder. Sie definieren die Anforderungen (Product Backlog) und entscheiden, _was_ gebaut wird.
- **Entwicklungs-Team:** Die Teilnehmer. Sie entscheiden, _wie_ die Anforderungen umgesetzt werden und wie viel Arbeit sie im Sprint schaffen.
- **Scrum Master (SM):** Kann anfangs von Ihnen übernommen werden. Später kann diese Rolle wöchentlich oder pro Sprint zwischen fortgeschrittenen Teilnehmern rotieren. Der SM sorgt dafür, dass der Prozess eingehalten wird und beseitigt Hindernisse.
### Der Scrum-Zyklus (Ablauf eines Sprints)
1. **Sprint Planning** (Anfang des Sprints, ca. 2-4 Stunden für 2 Wochen)
- **Was passiert?** Der PO stellt die wichtigsten User Stories aus dem Product Backlog vor. Das Entwicklungs-Team wählt aus, wie viele dieser Stories es im kommenden Sprint realistisch umsetzen kann.
- **Ergebnis:** Das **Sprint Backlog** (eine Liste der ausgewählten Stories für diesen Sprint) und ein **Sprint Goal** (ein kurzer Satz, der das Hauptziel des Sprints beschreibt, z.B. "Benutzer können sich authentifizieren und das Schwarze Brett sehen.").

2. **Daily Scrum** (Täglich, max. 15 Minuten)
- **Was passiert?** Das Entwicklungs-Team synchronisiert sich. Jeder beantwortet drei Fragen:
1. Was habe ich gestern getan, um das Sprint Goal zu erreichen?
2. Was werde ich heute tun, um das Sprint Goal zu erreichen?
3. Sehe ich irgendwelche Hindernisse (Impediments)?
- **Zweck:** Tägliche Abstimmung und schnelle Identifikation von Problemen.

3. **Sprint Review** (Ende des Sprints, ca. 1-2 Stunden)
- **Was passiert?** Das Entwicklungs-Team präsentiert die "fertigen" Funktionen (gemäß DoD) live am System. Der PO und andere Stakeholder (andere Ausbilder, Leitung) geben Feedback.
- **Zweck:** Demonstration des Fortschritts und Einholen von Feedback, das direkt in das Product Backlog für die nächsten Sprints einfließen kann.

4. **Sprint Retrospective** (Ende des Sprints, nach dem Review, ca. 1-1.5 Stunden)
- **Was passiert?** Nur das Scrum-Team (PO, SM, Entwickler) nimmt teil. Man blickt auf den vergangenen Sprint zurück und bespricht:
1. Was lief gut?
2. Was lief nicht so gut?
3. Was können wir im nächsten Sprint verbessern?
- **Zweck:** Kontinuierliche Verbesserung des Prozesses und der Zusammenarbeit. Dies ist ein extrem wichtiger Lernmoment für die Teilnehmer.
## Phase 2: Abbildung in Azure DevOps
Azure DevOps ist perfekt geeignet, um diesen gesamten Prozess digital zu unterstützen. Hier ist die Zuordnung der Konzepte und Dokumente zum Werkzeug:
- **Product Backlog / Sprint Backlog:** Wird in **Azure Boards** verwaltet.
- Sie legen ein Projekt an (z.B. "RehaNet").
- Epics, Features und User Stories werden als "Work Items" erfasst. Sie können Prioritäten per Drag-and-drop ändern.
- Sie definieren "Sprints" (Iterations) mit Start- und Enddatum. Im Sprint Planning ziehen Sie die Stories vom Product Backlog in den jeweiligen Sprint.
- Das **Taskboard** in Azure Boards visualisiert den Fortschritt der Aufgaben (z.B. Spalten: To Do, In Progress, In Review, Done).

- **Code-Verwaltung und Code-Reviews:** Wird in **Azure Repos** gehandhabt.
- Sie erstellen ein Git-Repository für das .NET-Backend und eines für das Angular-Frontend.
- Die Teilnehmer arbeiten mit Branches. Wenn eine Funktion fertig ist, erstellen sie einen **Pull Request**. Hier findet das im DoD geforderte Code Review statt. Andere Teilnehmer kommentieren den Code, bevor er in den Haupt-Branch (z.B. main oder develop) gemerged wird.

- **Definition of Done (DoD) durchsetzen:**
- In **Azure Pipelines** können Sie automatisierte Builds (CI/CD) einrichten. Ein Pull Request kann z.B. so konfiguriert werden, dass er nur gemerged werden darf, wenn der Build erfolgreich ist und alle Unit-Tests durchlaufen. Das automatisiert Teile der DoD.

- **Dokumentation (Product Vision, Personas, DoD):**
- Das **Azure DevOps Wiki** ist der perfekte Ort, um diese "lebenden Dokumente" zu speichern. Jeder im Team hat Zugriff darauf. Sie sind versioniert und leicht zu bearbeiten.
- **Fortschritt visualisieren:**
- Azure Boards generiert automatisch **Burndown Charts** für den Sprint, die visualisieren, ob das Team im Plan ist.
## Didaktische Empfehlungen für den Ausbildungskontext
- **Komplexität langsam steigern:** Beginnen Sie mit einem sehr einfachen DoD und erweitern Sie es schrittweise. Im ersten Sprint reicht vielleicht "Code ist im Repo", später kommt "Unit-Tests" und "Code Review" dazu.
- **Fehlerkultur etablieren:** Betonen Sie, dass die Retrospektive ein sicherer Raum ist. Fehler in der Planung oder Umsetzung sind Lernchancen, keine Versäumnisse.
- **Paarprogrammierung:** Lassen Sie Teilnehmer an einer User Story zu zweit arbeiten. Das fördert den Wissensaustausch enorm.
- **Fokus auf vertikale Slices:** Jede User Story sollte "vertikal" sein, d.h. sie umfasst einen kleinen Teil der Funktionalität durch alle Schichten (UI in Angular, Logik in .NET, Datenbank). So lernen die Teilnehmer das Zusammenspiel der Technologien.
