# Rapport — Load test 50k

**Test exécuté** : `task load-50k` (load test, 50 000 films)

## 1. Capture Grafana

_Collez ici une capture d’écran du dashboard Grafana (http://localhost:3000/d/k6-load-testing/k6-load-testing) pendant ou après l’exécution du test._

<!-- Remplacer par votre capture, ex. : ![Capture load-50k](captures/sample.png) -->

![Capture load-50k](captures/load-50k.png)
![Capture spike-50k](captures/spike-50k.png)
![Capture load-500k](captures/load-500k.png)
![Capture spike-500k](captures/spike-500k.png)

## 2. Observations

_Décrivez ce que vous constatez lors de l’exécution du test (débit, latence, erreurs, comportement du système, etc.)._

- Ordinateur en surchauffe
- Certaines erreurs à la fin de test de performance des 500k
- Latence sur le système
- Crash de l'ordinateur (nous avons du relancer le load 500k)

Si le service avait été hebergé sur cet ordinateur, pour 500k chargement, il aurait été inadpté.
