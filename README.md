# Frosty Targets – 3AHMNS

Unity-Version: **6000.3.24f1**. Projekt: Frosty Targets.

## Projekt öffnen
1. Unity Hub öffnen, **Add project from disk** wählen und diesen Ordner auswählen.
2. Unity **6000.3.24f1** verwenden und den ersten Paketimport abwarten.
3. Szene `Assets/MyGame/Scenes/ShootingScene.unity` öffnen, **Play** drücken.
4. `Assets/MyGame/Scripts/GameManager.cs` und `Target.cs` untersuchen.

## Hinweis bei `UnityEngine.UI` / `Text`-Fehlern
Das Paket **Unity UI (uGUI)** ist unter `Packages/manifest.json` als `com.unity.ugui` eingetragen. Falls trotzdem CS0234 oder CS0246 erscheint: `Window > Package Management > Package Manager` öffnen und unter **In Project** prüfen, ob Unity UI geladen ist. Im Paketmanager **Refresh/Resolve** ausführen; gegebenenfalls Unity schließen und den Ordner `Library` löschen, dann erneut öffnen. Nicht die `using UnityEngine.UI`-Zeile entfernen: sie wird für die vorhandene Punkteanzeige gebraucht.

## Unterricht
Das vorhandene Spawning, der Score und der Sieg bei zehn Treffern sind **Ausgangscode**. Schüler:innen erweitern diese Mechaniken anhand der GitHub-Issues. Der Erstimport ist eine Ausgangsversion; keine Aufgaben sind vorweg implementiert.

# Dokumentation der Ausgangsversion - yGuerel

## Unveränderter Spielablauf
Jede Sekunde erscheinen Zielscheiben zufällig verteilt auf dem Bildschirm.
Wenn man mit dem Maus-Cursor (In Form eines umkreisten Fadenkreuzes) auf eine Zielscheibe clickt, verschwindet diese und man bekommt einen Punkt. Beim clicken ertönt ein "Schuss" Sound-Effekt, egal ob man auf eine Zielscheibe clickt oder in´s Leere.

Wenn man 10 Punkte erreicht erscheint ein Text der lautet (In blauer leicht abgeschrägter Schrift) "GEWONNEN". Auch hören die Zielscheiben auf zu erscheinen, jedoch wird der "Schuss" SFX weiterhin abgespielt wenn man clickt.

Zu erwähnen ist noch, dass maximal __zwei__ Zielscheiben gleichzeitig auf dem Bildschirm sein können. Wenn zwei Zielscheiben schon vorhanden sind und ein nächster erscheint, wird die älteste Zielscheibe (ohne das Punkte vergeben werden) zerstört. Auch können Zielscheiben übereinander existieren.

## Wirkung der Scripten
**__Target Script__**
_In diesem Script wird das Verhalten der Zielscheiben geregelt._
	1. Void-Start. Im Void-Start wird als erstes die Verbindung zum GameManager-Script 	aufgebaut: _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();_
	Danach wird geregelt, dass sich die Zielscheibe nach 2 Sekunden selber zerstören soll:
	_Destroy(gameObject, 2f_

	2. Void-OnMouseDown. Wenn man auf die Zielscheibe drückt wird als erstes die 	"IncrementScore"-Methode aus dem "GameManager"-Script aufgerufen, diese sorgt dafür das 	dann der Punkte-Zähler sich um eins erhöht: _gameManager.IncrementScore();_
	Danach wird zerstört das GameObject sich selbst: _Destroy(gameObject);_

##__GameManager Script__##
_Dieses Script widmet sich der Erschaffung von Zielscheiben und dem Score etc.__
	1. Void-Start. Es wird geregelt das sich im sekündlichen Intervall der Void "Spawn" 	auslösen soll: _InvokeRepeating("Spawn",1f,1f);_

	2. Void-Update. In diesem befinden sich zwei "If-Statements". Im ersten wird bestimmt, 	dass wenn "Win"= Wahr ist, der Void "Spawn" sich nichtmehr auslösen soll.
	Danach wird geregelt, dass wenn man mit der Maus clickt, das der "Schuss" SFX abgespielt 	werden soll.

	3. Void-Spawn. Hier wird als erstes eine zufällige Position ausgesucht, wonach eine 	Zielscheibe erschaffen wird die sich dann auf dieser Position befindet.

	4. Void-IncrementScore. Hier wird geregelt das sich die Zahl im Score immer erhöht.
	Hier befindet sich auch ein "If-Statement" im falle, dass der Spieler 10 Punkte 	erreicht, wonach "Win" auf wahr umgestellt wird und der "WinSprite" aktiviert wird:
	_win = true; | winSprite.SetActive(true);_

## Was ich plane
Ich plane verschiedene Zielscheiben mit verschiedenen Punkte-Werten zu erstellen, auch das sich diese Zielscheiben bewegen. Weitere Ideen werden mit der Zeit hier dokumentiert.
