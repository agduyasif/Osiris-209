# -*- coding: utf-8 -*-
import os
import random

import maya.cmds as cmds
import maya.mel as mel

CM = 100.0
RADIO = 0.40 * CM
ESTIRAR_Y = 1.3
PANZA = 0.22
PUNTA = 0.15
RUIDO = 0.015 * CM
SEMILLA = 209
CANT_RAICES = 4
CARAS_POROS = [25, 34, 40, 55]
RADIO_PORO = 0.06 * CM
COLOR_BASE = (0.12, 0.05, 0.18)

EXPORTAR = True
RUTA_FBX = "D:/GitHub/Osiris-209/Assets/Scenes/FrancoSendrowicz/Vainas Esporas/Visual/Vaina.fbx"


def limpiar():
    viejos = cmds.ls("Vaina", "Vaina_tmp_*", type="transform") or []
    if viejos:
        cmds.delete(viejos)


def pintar(componentes, valor):
    cmds.polyColorPerVertex(componentes, rgb=(valor, valor, valor), alpha=1.0,
                            colorDisplayOption=True)


def vertices(obj):
    n = cmds.polyEvaluate(obj, vertex=True)
    return ["%s.vtx[%d]" % (obj, i) for i in range(n)]


def centro_cara(cara):
    p = cmds.xform(cara, query=True, worldSpace=True, translation=True)
    n = len(p) // 3
    return [sum(p[i::3]) / n for i in range(3)]


def crear_bulbo():
    bulbo = cmds.polySphere(name="Vaina_tmp_bulbo", radius=RADIO,
                            subdivisionsAxis=12, subdivisionsHeight=8,
                            constructionHistory=False)[0]
    cmds.scale(1, ESTIRAR_Y, 1, bulbo)
    cmds.makeIdentity(bulbo, apply=True, scale=True)

    alto = RADIO * ESTIRAR_Y
    for v in vertices(bulbo):
        x, y, z = cmds.xform(v, query=True, objectSpace=True, translation=True)
        h = y / alto
        f = 1.0 + PANZA * (-h) if h < 0 else 1.0 - PUNTA * h
        x = x * f + random.uniform(-RUIDO, RUIDO)
        y = y + random.uniform(-RUIDO, RUIDO)
        z = z * f + random.uniform(-RUIDO, RUIDO)
        cmds.xform(v, objectSpace=True, translation=(x, y, z))

    pintar(bulbo + ".vtx[*]", 0.0)
    return bulbo


def crear_poros(bulbo):
    poros = []
    for i, c in enumerate(CARAS_POROS):
        x, y, z = centro_cara("%s.f[%d]" % (bulbo, c))
        largo = (x * x + y * y + z * z) ** 0.5
        nx, ny, nz = x / largo, y / largo, z / largo
        r = RADIO_PORO * random.uniform(0.8, 1.15)
        poro = cmds.polySphere(name="Vaina_tmp_poro%d" % i, radius=r,
                               subdivisionsAxis=6, subdivisionsHeight=3,
                               constructionHistory=False)[0]
        cmds.scale(1, 1, 0.6, poro)
        cmds.aimConstraint(bulbo, poro, aimVector=(0, 0, -1))
        cmds.delete(poro, constraints=True)
        cmds.move(x + nx * r * 0.15, y + ny * r * 0.15, z + nz * r * 0.15, poro)
        cmds.makeIdentity(poro, apply=True, translate=True, rotate=True, scale=True)
        pintar(poro + ".vtx[*]", 1.0)
        poros.append(poro)
    return poros


def crear_raiz(i):
    largo = random.uniform(0.40, 0.50) * CM
    raiz = cmds.polyCylinder(name="Vaina_tmp_raiz%d" % i, radius=0.075 * CM,
                             height=largo, subdivisionsAxis=5,
                             subdivisionsHeight=2, subdivisionsCaps=0,
                             constructionHistory=False)[0]

    for v in vertices(raiz):
        x, y, z = cmds.xform(v, query=True, objectSpace=True, translation=True)
        f = 0.3 + 0.7 * ((y + largo / 2.0) / largo)
        cmds.xform(v, objectSpace=True, translation=(x * f, y, z * f))

    cmds.move(0, -largo / 2.0, 0, raiz + ".vtx[*]", relative=True)
    cmds.rotate(0, 0, random.uniform(45, 60), raiz)
    cmds.makeIdentity(raiz, apply=True, rotate=True)
    cmds.move(RADIO * 0.55, -RADIO * ESTIRAR_Y * 0.70, 0, raiz + ".vtx[*]", relative=True)
    cmds.rotate(0, i * (360.0 / CANT_RAICES) + random.uniform(-15, 15), 0, raiz)
    cmds.makeIdentity(raiz, apply=True, rotate=True)

    pintar(raiz + ".vtx[*]", 0.0)
    return raiz


def asignar_material(obj):
    if not cmds.objExists("MAT_Vaina"):
        mat = cmds.shadingNode("lambert", asShader=True, name="MAT_Vaina")
        sg = cmds.sets(renderable=True, noSurfaceShader=True, empty=True, name="MAT_VainaSG")
        cmds.connectAttr(mat + ".outColor", sg + ".surfaceShader", force=True)
    cmds.setAttr("MAT_Vaina.color", *COLOR_BASE, type="double3")
    cmds.sets(obj, edit=True, forceElement="MAT_VainaSG")


def exportar(obj):
    if not os.path.isdir(os.path.dirname(RUTA_FBX)):
        cmds.warning("No existe la carpeta de RUTA_FBX")
        return
    cmds.loadPlugin("fbxmaya", quiet=True)
    cmds.select(obj, replace=True)
    mel.eval("FBXResetExport")
    mel.eval("FBXExportSmoothingGroups -v true")
    mel.eval("FBXExportInputConnections -v false")
    mel.eval('FBXExport -f "%s" -s' % RUTA_FBX)


def construir_vaina():
    random.seed(SEMILLA)
    limpiar()

    bulbo = crear_bulbo()
    piezas = [bulbo] + crear_poros(bulbo)
    for i in range(CANT_RAICES):
        piezas.append(crear_raiz(i))

    vaina = cmds.polyUnite(piezas, name="Vaina")[0]
    cmds.delete(vaina, constructionHistory=True)
    sobrantes = cmds.ls("Vaina_tmp_*", type="transform") or []
    if sobrantes:
        cmds.delete(sobrantes)

    cmds.xform(vaina, worldSpace=True, pivots=(0, 0, 0))
    cmds.makeIdentity(vaina, apply=True, translate=True, rotate=True, scale=True)
    cmds.polySoftEdge(vaina, angle=0, constructionHistory=False)
    cmds.setAttr(cmds.listRelatives(vaina, shapes=True)[0] + ".displayColors", 1)
    asignar_material(vaina)

    print("Triangulos: %d" % cmds.polyEvaluate(vaina, triangle=True))
    print("Base: %.2f m" % (cmds.exactWorldBoundingBox(vaina)[1] / CM))

    if EXPORTAR:
        exportar(vaina)
    cmds.select(vaina, replace=True)
    return vaina


construir_vaina()
