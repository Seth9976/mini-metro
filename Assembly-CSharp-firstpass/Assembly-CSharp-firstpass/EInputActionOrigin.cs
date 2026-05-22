using System;

namespace Steamworks
{
	// Token: 0x0200010B RID: 267
	public enum EInputActionOrigin
	{
		// Token: 0x04000558 RID: 1368
		k_EInputActionOrigin_None,
		// Token: 0x04000559 RID: 1369
		k_EInputActionOrigin_SteamController_A,
		// Token: 0x0400055A RID: 1370
		k_EInputActionOrigin_SteamController_B,
		// Token: 0x0400055B RID: 1371
		k_EInputActionOrigin_SteamController_X,
		// Token: 0x0400055C RID: 1372
		k_EInputActionOrigin_SteamController_Y,
		// Token: 0x0400055D RID: 1373
		k_EInputActionOrigin_SteamController_LeftBumper,
		// Token: 0x0400055E RID: 1374
		k_EInputActionOrigin_SteamController_RightBumper,
		// Token: 0x0400055F RID: 1375
		k_EInputActionOrigin_SteamController_LeftGrip,
		// Token: 0x04000560 RID: 1376
		k_EInputActionOrigin_SteamController_RightGrip,
		// Token: 0x04000561 RID: 1377
		k_EInputActionOrigin_SteamController_Start,
		// Token: 0x04000562 RID: 1378
		k_EInputActionOrigin_SteamController_Back,
		// Token: 0x04000563 RID: 1379
		k_EInputActionOrigin_SteamController_LeftPad_Touch,
		// Token: 0x04000564 RID: 1380
		k_EInputActionOrigin_SteamController_LeftPad_Swipe,
		// Token: 0x04000565 RID: 1381
		k_EInputActionOrigin_SteamController_LeftPad_Click,
		// Token: 0x04000566 RID: 1382
		k_EInputActionOrigin_SteamController_LeftPad_DPadNorth,
		// Token: 0x04000567 RID: 1383
		k_EInputActionOrigin_SteamController_LeftPad_DPadSouth,
		// Token: 0x04000568 RID: 1384
		k_EInputActionOrigin_SteamController_LeftPad_DPadWest,
		// Token: 0x04000569 RID: 1385
		k_EInputActionOrigin_SteamController_LeftPad_DPadEast,
		// Token: 0x0400056A RID: 1386
		k_EInputActionOrigin_SteamController_RightPad_Touch,
		// Token: 0x0400056B RID: 1387
		k_EInputActionOrigin_SteamController_RightPad_Swipe,
		// Token: 0x0400056C RID: 1388
		k_EInputActionOrigin_SteamController_RightPad_Click,
		// Token: 0x0400056D RID: 1389
		k_EInputActionOrigin_SteamController_RightPad_DPadNorth,
		// Token: 0x0400056E RID: 1390
		k_EInputActionOrigin_SteamController_RightPad_DPadSouth,
		// Token: 0x0400056F RID: 1391
		k_EInputActionOrigin_SteamController_RightPad_DPadWest,
		// Token: 0x04000570 RID: 1392
		k_EInputActionOrigin_SteamController_RightPad_DPadEast,
		// Token: 0x04000571 RID: 1393
		k_EInputActionOrigin_SteamController_LeftTrigger_Pull,
		// Token: 0x04000572 RID: 1394
		k_EInputActionOrigin_SteamController_LeftTrigger_Click,
		// Token: 0x04000573 RID: 1395
		k_EInputActionOrigin_SteamController_RightTrigger_Pull,
		// Token: 0x04000574 RID: 1396
		k_EInputActionOrigin_SteamController_RightTrigger_Click,
		// Token: 0x04000575 RID: 1397
		k_EInputActionOrigin_SteamController_LeftStick_Move,
		// Token: 0x04000576 RID: 1398
		k_EInputActionOrigin_SteamController_LeftStick_Click,
		// Token: 0x04000577 RID: 1399
		k_EInputActionOrigin_SteamController_LeftStick_DPadNorth,
		// Token: 0x04000578 RID: 1400
		k_EInputActionOrigin_SteamController_LeftStick_DPadSouth,
		// Token: 0x04000579 RID: 1401
		k_EInputActionOrigin_SteamController_LeftStick_DPadWest,
		// Token: 0x0400057A RID: 1402
		k_EInputActionOrigin_SteamController_LeftStick_DPadEast,
		// Token: 0x0400057B RID: 1403
		k_EInputActionOrigin_SteamController_Gyro_Move,
		// Token: 0x0400057C RID: 1404
		k_EInputActionOrigin_SteamController_Gyro_Pitch,
		// Token: 0x0400057D RID: 1405
		k_EInputActionOrigin_SteamController_Gyro_Yaw,
		// Token: 0x0400057E RID: 1406
		k_EInputActionOrigin_SteamController_Gyro_Roll,
		// Token: 0x0400057F RID: 1407
		k_EInputActionOrigin_SteamController_Reserved0,
		// Token: 0x04000580 RID: 1408
		k_EInputActionOrigin_SteamController_Reserved1,
		// Token: 0x04000581 RID: 1409
		k_EInputActionOrigin_SteamController_Reserved2,
		// Token: 0x04000582 RID: 1410
		k_EInputActionOrigin_SteamController_Reserved3,
		// Token: 0x04000583 RID: 1411
		k_EInputActionOrigin_SteamController_Reserved4,
		// Token: 0x04000584 RID: 1412
		k_EInputActionOrigin_SteamController_Reserved5,
		// Token: 0x04000585 RID: 1413
		k_EInputActionOrigin_SteamController_Reserved6,
		// Token: 0x04000586 RID: 1414
		k_EInputActionOrigin_SteamController_Reserved7,
		// Token: 0x04000587 RID: 1415
		k_EInputActionOrigin_SteamController_Reserved8,
		// Token: 0x04000588 RID: 1416
		k_EInputActionOrigin_SteamController_Reserved9,
		// Token: 0x04000589 RID: 1417
		k_EInputActionOrigin_SteamController_Reserved10,
		// Token: 0x0400058A RID: 1418
		k_EInputActionOrigin_PS4_X,
		// Token: 0x0400058B RID: 1419
		k_EInputActionOrigin_PS4_Circle,
		// Token: 0x0400058C RID: 1420
		k_EInputActionOrigin_PS4_Triangle,
		// Token: 0x0400058D RID: 1421
		k_EInputActionOrigin_PS4_Square,
		// Token: 0x0400058E RID: 1422
		k_EInputActionOrigin_PS4_LeftBumper,
		// Token: 0x0400058F RID: 1423
		k_EInputActionOrigin_PS4_RightBumper,
		// Token: 0x04000590 RID: 1424
		k_EInputActionOrigin_PS4_Options,
		// Token: 0x04000591 RID: 1425
		k_EInputActionOrigin_PS4_Share,
		// Token: 0x04000592 RID: 1426
		k_EInputActionOrigin_PS4_LeftPad_Touch,
		// Token: 0x04000593 RID: 1427
		k_EInputActionOrigin_PS4_LeftPad_Swipe,
		// Token: 0x04000594 RID: 1428
		k_EInputActionOrigin_PS4_LeftPad_Click,
		// Token: 0x04000595 RID: 1429
		k_EInputActionOrigin_PS4_LeftPad_DPadNorth,
		// Token: 0x04000596 RID: 1430
		k_EInputActionOrigin_PS4_LeftPad_DPadSouth,
		// Token: 0x04000597 RID: 1431
		k_EInputActionOrigin_PS4_LeftPad_DPadWest,
		// Token: 0x04000598 RID: 1432
		k_EInputActionOrigin_PS4_LeftPad_DPadEast,
		// Token: 0x04000599 RID: 1433
		k_EInputActionOrigin_PS4_RightPad_Touch,
		// Token: 0x0400059A RID: 1434
		k_EInputActionOrigin_PS4_RightPad_Swipe,
		// Token: 0x0400059B RID: 1435
		k_EInputActionOrigin_PS4_RightPad_Click,
		// Token: 0x0400059C RID: 1436
		k_EInputActionOrigin_PS4_RightPad_DPadNorth,
		// Token: 0x0400059D RID: 1437
		k_EInputActionOrigin_PS4_RightPad_DPadSouth,
		// Token: 0x0400059E RID: 1438
		k_EInputActionOrigin_PS4_RightPad_DPadWest,
		// Token: 0x0400059F RID: 1439
		k_EInputActionOrigin_PS4_RightPad_DPadEast,
		// Token: 0x040005A0 RID: 1440
		k_EInputActionOrigin_PS4_CenterPad_Touch,
		// Token: 0x040005A1 RID: 1441
		k_EInputActionOrigin_PS4_CenterPad_Swipe,
		// Token: 0x040005A2 RID: 1442
		k_EInputActionOrigin_PS4_CenterPad_Click,
		// Token: 0x040005A3 RID: 1443
		k_EInputActionOrigin_PS4_CenterPad_DPadNorth,
		// Token: 0x040005A4 RID: 1444
		k_EInputActionOrigin_PS4_CenterPad_DPadSouth,
		// Token: 0x040005A5 RID: 1445
		k_EInputActionOrigin_PS4_CenterPad_DPadWest,
		// Token: 0x040005A6 RID: 1446
		k_EInputActionOrigin_PS4_CenterPad_DPadEast,
		// Token: 0x040005A7 RID: 1447
		k_EInputActionOrigin_PS4_LeftTrigger_Pull,
		// Token: 0x040005A8 RID: 1448
		k_EInputActionOrigin_PS4_LeftTrigger_Click,
		// Token: 0x040005A9 RID: 1449
		k_EInputActionOrigin_PS4_RightTrigger_Pull,
		// Token: 0x040005AA RID: 1450
		k_EInputActionOrigin_PS4_RightTrigger_Click,
		// Token: 0x040005AB RID: 1451
		k_EInputActionOrigin_PS4_LeftStick_Move,
		// Token: 0x040005AC RID: 1452
		k_EInputActionOrigin_PS4_LeftStick_Click,
		// Token: 0x040005AD RID: 1453
		k_EInputActionOrigin_PS4_LeftStick_DPadNorth,
		// Token: 0x040005AE RID: 1454
		k_EInputActionOrigin_PS4_LeftStick_DPadSouth,
		// Token: 0x040005AF RID: 1455
		k_EInputActionOrigin_PS4_LeftStick_DPadWest,
		// Token: 0x040005B0 RID: 1456
		k_EInputActionOrigin_PS4_LeftStick_DPadEast,
		// Token: 0x040005B1 RID: 1457
		k_EInputActionOrigin_PS4_RightStick_Move,
		// Token: 0x040005B2 RID: 1458
		k_EInputActionOrigin_PS4_RightStick_Click,
		// Token: 0x040005B3 RID: 1459
		k_EInputActionOrigin_PS4_RightStick_DPadNorth,
		// Token: 0x040005B4 RID: 1460
		k_EInputActionOrigin_PS4_RightStick_DPadSouth,
		// Token: 0x040005B5 RID: 1461
		k_EInputActionOrigin_PS4_RightStick_DPadWest,
		// Token: 0x040005B6 RID: 1462
		k_EInputActionOrigin_PS4_RightStick_DPadEast,
		// Token: 0x040005B7 RID: 1463
		k_EInputActionOrigin_PS4_DPad_North,
		// Token: 0x040005B8 RID: 1464
		k_EInputActionOrigin_PS4_DPad_South,
		// Token: 0x040005B9 RID: 1465
		k_EInputActionOrigin_PS4_DPad_West,
		// Token: 0x040005BA RID: 1466
		k_EInputActionOrigin_PS4_DPad_East,
		// Token: 0x040005BB RID: 1467
		k_EInputActionOrigin_PS4_Gyro_Move,
		// Token: 0x040005BC RID: 1468
		k_EInputActionOrigin_PS4_Gyro_Pitch,
		// Token: 0x040005BD RID: 1469
		k_EInputActionOrigin_PS4_Gyro_Yaw,
		// Token: 0x040005BE RID: 1470
		k_EInputActionOrigin_PS4_Gyro_Roll,
		// Token: 0x040005BF RID: 1471
		k_EInputActionOrigin_PS4_DPad_Move,
		// Token: 0x040005C0 RID: 1472
		k_EInputActionOrigin_PS4_Reserved1,
		// Token: 0x040005C1 RID: 1473
		k_EInputActionOrigin_PS4_Reserved2,
		// Token: 0x040005C2 RID: 1474
		k_EInputActionOrigin_PS4_Reserved3,
		// Token: 0x040005C3 RID: 1475
		k_EInputActionOrigin_PS4_Reserved4,
		// Token: 0x040005C4 RID: 1476
		k_EInputActionOrigin_PS4_Reserved5,
		// Token: 0x040005C5 RID: 1477
		k_EInputActionOrigin_PS4_Reserved6,
		// Token: 0x040005C6 RID: 1478
		k_EInputActionOrigin_PS4_Reserved7,
		// Token: 0x040005C7 RID: 1479
		k_EInputActionOrigin_PS4_Reserved8,
		// Token: 0x040005C8 RID: 1480
		k_EInputActionOrigin_PS4_Reserved9,
		// Token: 0x040005C9 RID: 1481
		k_EInputActionOrigin_PS4_Reserved10,
		// Token: 0x040005CA RID: 1482
		k_EInputActionOrigin_XBoxOne_A,
		// Token: 0x040005CB RID: 1483
		k_EInputActionOrigin_XBoxOne_B,
		// Token: 0x040005CC RID: 1484
		k_EInputActionOrigin_XBoxOne_X,
		// Token: 0x040005CD RID: 1485
		k_EInputActionOrigin_XBoxOne_Y,
		// Token: 0x040005CE RID: 1486
		k_EInputActionOrigin_XBoxOne_LeftBumper,
		// Token: 0x040005CF RID: 1487
		k_EInputActionOrigin_XBoxOne_RightBumper,
		// Token: 0x040005D0 RID: 1488
		k_EInputActionOrigin_XBoxOne_Menu,
		// Token: 0x040005D1 RID: 1489
		k_EInputActionOrigin_XBoxOne_View,
		// Token: 0x040005D2 RID: 1490
		k_EInputActionOrigin_XBoxOne_LeftTrigger_Pull,
		// Token: 0x040005D3 RID: 1491
		k_EInputActionOrigin_XBoxOne_LeftTrigger_Click,
		// Token: 0x040005D4 RID: 1492
		k_EInputActionOrigin_XBoxOne_RightTrigger_Pull,
		// Token: 0x040005D5 RID: 1493
		k_EInputActionOrigin_XBoxOne_RightTrigger_Click,
		// Token: 0x040005D6 RID: 1494
		k_EInputActionOrigin_XBoxOne_LeftStick_Move,
		// Token: 0x040005D7 RID: 1495
		k_EInputActionOrigin_XBoxOne_LeftStick_Click,
		// Token: 0x040005D8 RID: 1496
		k_EInputActionOrigin_XBoxOne_LeftStick_DPadNorth,
		// Token: 0x040005D9 RID: 1497
		k_EInputActionOrigin_XBoxOne_LeftStick_DPadSouth,
		// Token: 0x040005DA RID: 1498
		k_EInputActionOrigin_XBoxOne_LeftStick_DPadWest,
		// Token: 0x040005DB RID: 1499
		k_EInputActionOrigin_XBoxOne_LeftStick_DPadEast,
		// Token: 0x040005DC RID: 1500
		k_EInputActionOrigin_XBoxOne_RightStick_Move,
		// Token: 0x040005DD RID: 1501
		k_EInputActionOrigin_XBoxOne_RightStick_Click,
		// Token: 0x040005DE RID: 1502
		k_EInputActionOrigin_XBoxOne_RightStick_DPadNorth,
		// Token: 0x040005DF RID: 1503
		k_EInputActionOrigin_XBoxOne_RightStick_DPadSouth,
		// Token: 0x040005E0 RID: 1504
		k_EInputActionOrigin_XBoxOne_RightStick_DPadWest,
		// Token: 0x040005E1 RID: 1505
		k_EInputActionOrigin_XBoxOne_RightStick_DPadEast,
		// Token: 0x040005E2 RID: 1506
		k_EInputActionOrigin_XBoxOne_DPad_North,
		// Token: 0x040005E3 RID: 1507
		k_EInputActionOrigin_XBoxOne_DPad_South,
		// Token: 0x040005E4 RID: 1508
		k_EInputActionOrigin_XBoxOne_DPad_West,
		// Token: 0x040005E5 RID: 1509
		k_EInputActionOrigin_XBoxOne_DPad_East,
		// Token: 0x040005E6 RID: 1510
		k_EInputActionOrigin_XBoxOne_DPad_Move,
		// Token: 0x040005E7 RID: 1511
		k_EInputActionOrigin_XBoxOne_Reserved1,
		// Token: 0x040005E8 RID: 1512
		k_EInputActionOrigin_XBoxOne_Reserved2,
		// Token: 0x040005E9 RID: 1513
		k_EInputActionOrigin_XBoxOne_Reserved3,
		// Token: 0x040005EA RID: 1514
		k_EInputActionOrigin_XBoxOne_Reserved4,
		// Token: 0x040005EB RID: 1515
		k_EInputActionOrigin_XBoxOne_Reserved5,
		// Token: 0x040005EC RID: 1516
		k_EInputActionOrigin_XBoxOne_Reserved6,
		// Token: 0x040005ED RID: 1517
		k_EInputActionOrigin_XBoxOne_Reserved7,
		// Token: 0x040005EE RID: 1518
		k_EInputActionOrigin_XBoxOne_Reserved8,
		// Token: 0x040005EF RID: 1519
		k_EInputActionOrigin_XBoxOne_Reserved9,
		// Token: 0x040005F0 RID: 1520
		k_EInputActionOrigin_XBoxOne_Reserved10,
		// Token: 0x040005F1 RID: 1521
		k_EInputActionOrigin_XBox360_A,
		// Token: 0x040005F2 RID: 1522
		k_EInputActionOrigin_XBox360_B,
		// Token: 0x040005F3 RID: 1523
		k_EInputActionOrigin_XBox360_X,
		// Token: 0x040005F4 RID: 1524
		k_EInputActionOrigin_XBox360_Y,
		// Token: 0x040005F5 RID: 1525
		k_EInputActionOrigin_XBox360_LeftBumper,
		// Token: 0x040005F6 RID: 1526
		k_EInputActionOrigin_XBox360_RightBumper,
		// Token: 0x040005F7 RID: 1527
		k_EInputActionOrigin_XBox360_Start,
		// Token: 0x040005F8 RID: 1528
		k_EInputActionOrigin_XBox360_Back,
		// Token: 0x040005F9 RID: 1529
		k_EInputActionOrigin_XBox360_LeftTrigger_Pull,
		// Token: 0x040005FA RID: 1530
		k_EInputActionOrigin_XBox360_LeftTrigger_Click,
		// Token: 0x040005FB RID: 1531
		k_EInputActionOrigin_XBox360_RightTrigger_Pull,
		// Token: 0x040005FC RID: 1532
		k_EInputActionOrigin_XBox360_RightTrigger_Click,
		// Token: 0x040005FD RID: 1533
		k_EInputActionOrigin_XBox360_LeftStick_Move,
		// Token: 0x040005FE RID: 1534
		k_EInputActionOrigin_XBox360_LeftStick_Click,
		// Token: 0x040005FF RID: 1535
		k_EInputActionOrigin_XBox360_LeftStick_DPadNorth,
		// Token: 0x04000600 RID: 1536
		k_EInputActionOrigin_XBox360_LeftStick_DPadSouth,
		// Token: 0x04000601 RID: 1537
		k_EInputActionOrigin_XBox360_LeftStick_DPadWest,
		// Token: 0x04000602 RID: 1538
		k_EInputActionOrigin_XBox360_LeftStick_DPadEast,
		// Token: 0x04000603 RID: 1539
		k_EInputActionOrigin_XBox360_RightStick_Move,
		// Token: 0x04000604 RID: 1540
		k_EInputActionOrigin_XBox360_RightStick_Click,
		// Token: 0x04000605 RID: 1541
		k_EInputActionOrigin_XBox360_RightStick_DPadNorth,
		// Token: 0x04000606 RID: 1542
		k_EInputActionOrigin_XBox360_RightStick_DPadSouth,
		// Token: 0x04000607 RID: 1543
		k_EInputActionOrigin_XBox360_RightStick_DPadWest,
		// Token: 0x04000608 RID: 1544
		k_EInputActionOrigin_XBox360_RightStick_DPadEast,
		// Token: 0x04000609 RID: 1545
		k_EInputActionOrigin_XBox360_DPad_North,
		// Token: 0x0400060A RID: 1546
		k_EInputActionOrigin_XBox360_DPad_South,
		// Token: 0x0400060B RID: 1547
		k_EInputActionOrigin_XBox360_DPad_West,
		// Token: 0x0400060C RID: 1548
		k_EInputActionOrigin_XBox360_DPad_East,
		// Token: 0x0400060D RID: 1549
		k_EInputActionOrigin_XBox360_DPad_Move,
		// Token: 0x0400060E RID: 1550
		k_EInputActionOrigin_XBox360_Reserved1,
		// Token: 0x0400060F RID: 1551
		k_EInputActionOrigin_XBox360_Reserved2,
		// Token: 0x04000610 RID: 1552
		k_EInputActionOrigin_XBox360_Reserved3,
		// Token: 0x04000611 RID: 1553
		k_EInputActionOrigin_XBox360_Reserved4,
		// Token: 0x04000612 RID: 1554
		k_EInputActionOrigin_XBox360_Reserved5,
		// Token: 0x04000613 RID: 1555
		k_EInputActionOrigin_XBox360_Reserved6,
		// Token: 0x04000614 RID: 1556
		k_EInputActionOrigin_XBox360_Reserved7,
		// Token: 0x04000615 RID: 1557
		k_EInputActionOrigin_XBox360_Reserved8,
		// Token: 0x04000616 RID: 1558
		k_EInputActionOrigin_XBox360_Reserved9,
		// Token: 0x04000617 RID: 1559
		k_EInputActionOrigin_XBox360_Reserved10,
		// Token: 0x04000618 RID: 1560
		k_EInputActionOrigin_Switch_A,
		// Token: 0x04000619 RID: 1561
		k_EInputActionOrigin_Switch_B,
		// Token: 0x0400061A RID: 1562
		k_EInputActionOrigin_Switch_X,
		// Token: 0x0400061B RID: 1563
		k_EInputActionOrigin_Switch_Y,
		// Token: 0x0400061C RID: 1564
		k_EInputActionOrigin_Switch_LeftBumper,
		// Token: 0x0400061D RID: 1565
		k_EInputActionOrigin_Switch_RightBumper,
		// Token: 0x0400061E RID: 1566
		k_EInputActionOrigin_Switch_Plus,
		// Token: 0x0400061F RID: 1567
		k_EInputActionOrigin_Switch_Minus,
		// Token: 0x04000620 RID: 1568
		k_EInputActionOrigin_Switch_Capture,
		// Token: 0x04000621 RID: 1569
		k_EInputActionOrigin_Switch_LeftTrigger_Pull,
		// Token: 0x04000622 RID: 1570
		k_EInputActionOrigin_Switch_LeftTrigger_Click,
		// Token: 0x04000623 RID: 1571
		k_EInputActionOrigin_Switch_RightTrigger_Pull,
		// Token: 0x04000624 RID: 1572
		k_EInputActionOrigin_Switch_RightTrigger_Click,
		// Token: 0x04000625 RID: 1573
		k_EInputActionOrigin_Switch_LeftStick_Move,
		// Token: 0x04000626 RID: 1574
		k_EInputActionOrigin_Switch_LeftStick_Click,
		// Token: 0x04000627 RID: 1575
		k_EInputActionOrigin_Switch_LeftStick_DPadNorth,
		// Token: 0x04000628 RID: 1576
		k_EInputActionOrigin_Switch_LeftStick_DPadSouth,
		// Token: 0x04000629 RID: 1577
		k_EInputActionOrigin_Switch_LeftStick_DPadWest,
		// Token: 0x0400062A RID: 1578
		k_EInputActionOrigin_Switch_LeftStick_DPadEast,
		// Token: 0x0400062B RID: 1579
		k_EInputActionOrigin_Switch_RightStick_Move,
		// Token: 0x0400062C RID: 1580
		k_EInputActionOrigin_Switch_RightStick_Click,
		// Token: 0x0400062D RID: 1581
		k_EInputActionOrigin_Switch_RightStick_DPadNorth,
		// Token: 0x0400062E RID: 1582
		k_EInputActionOrigin_Switch_RightStick_DPadSouth,
		// Token: 0x0400062F RID: 1583
		k_EInputActionOrigin_Switch_RightStick_DPadWest,
		// Token: 0x04000630 RID: 1584
		k_EInputActionOrigin_Switch_RightStick_DPadEast,
		// Token: 0x04000631 RID: 1585
		k_EInputActionOrigin_Switch_DPad_North,
		// Token: 0x04000632 RID: 1586
		k_EInputActionOrigin_Switch_DPad_South,
		// Token: 0x04000633 RID: 1587
		k_EInputActionOrigin_Switch_DPad_West,
		// Token: 0x04000634 RID: 1588
		k_EInputActionOrigin_Switch_DPad_East,
		// Token: 0x04000635 RID: 1589
		k_EInputActionOrigin_Switch_ProGyro_Move,
		// Token: 0x04000636 RID: 1590
		k_EInputActionOrigin_Switch_ProGyro_Pitch,
		// Token: 0x04000637 RID: 1591
		k_EInputActionOrigin_Switch_ProGyro_Yaw,
		// Token: 0x04000638 RID: 1592
		k_EInputActionOrigin_Switch_ProGyro_Roll,
		// Token: 0x04000639 RID: 1593
		k_EInputActionOrigin_Switch_DPad_Move,
		// Token: 0x0400063A RID: 1594
		k_EInputActionOrigin_Switch_Reserved1,
		// Token: 0x0400063B RID: 1595
		k_EInputActionOrigin_Switch_Reserved2,
		// Token: 0x0400063C RID: 1596
		k_EInputActionOrigin_Switch_Reserved3,
		// Token: 0x0400063D RID: 1597
		k_EInputActionOrigin_Switch_Reserved4,
		// Token: 0x0400063E RID: 1598
		k_EInputActionOrigin_Switch_Reserved5,
		// Token: 0x0400063F RID: 1599
		k_EInputActionOrigin_Switch_Reserved6,
		// Token: 0x04000640 RID: 1600
		k_EInputActionOrigin_Switch_Reserved7,
		// Token: 0x04000641 RID: 1601
		k_EInputActionOrigin_Switch_Reserved8,
		// Token: 0x04000642 RID: 1602
		k_EInputActionOrigin_Switch_Reserved9,
		// Token: 0x04000643 RID: 1603
		k_EInputActionOrigin_Switch_Reserved10,
		// Token: 0x04000644 RID: 1604
		k_EInputActionOrigin_Switch_RightGyro_Move,
		// Token: 0x04000645 RID: 1605
		k_EInputActionOrigin_Switch_RightGyro_Pitch,
		// Token: 0x04000646 RID: 1606
		k_EInputActionOrigin_Switch_RightGyro_Yaw,
		// Token: 0x04000647 RID: 1607
		k_EInputActionOrigin_Switch_RightGyro_Roll,
		// Token: 0x04000648 RID: 1608
		k_EInputActionOrigin_Switch_LeftGyro_Move,
		// Token: 0x04000649 RID: 1609
		k_EInputActionOrigin_Switch_LeftGyro_Pitch,
		// Token: 0x0400064A RID: 1610
		k_EInputActionOrigin_Switch_LeftGyro_Yaw,
		// Token: 0x0400064B RID: 1611
		k_EInputActionOrigin_Switch_LeftGyro_Roll,
		// Token: 0x0400064C RID: 1612
		k_EInputActionOrigin_Switch_LeftGrip_Lower,
		// Token: 0x0400064D RID: 1613
		k_EInputActionOrigin_Switch_LeftGrip_Upper,
		// Token: 0x0400064E RID: 1614
		k_EInputActionOrigin_Switch_RightGrip_Lower,
		// Token: 0x0400064F RID: 1615
		k_EInputActionOrigin_Switch_RightGrip_Upper,
		// Token: 0x04000650 RID: 1616
		k_EInputActionOrigin_Switch_Reserved11,
		// Token: 0x04000651 RID: 1617
		k_EInputActionOrigin_Switch_Reserved12,
		// Token: 0x04000652 RID: 1618
		k_EInputActionOrigin_Switch_Reserved13,
		// Token: 0x04000653 RID: 1619
		k_EInputActionOrigin_Switch_Reserved14,
		// Token: 0x04000654 RID: 1620
		k_EInputActionOrigin_Switch_Reserved15,
		// Token: 0x04000655 RID: 1621
		k_EInputActionOrigin_Switch_Reserved16,
		// Token: 0x04000656 RID: 1622
		k_EInputActionOrigin_Switch_Reserved17,
		// Token: 0x04000657 RID: 1623
		k_EInputActionOrigin_Switch_Reserved18,
		// Token: 0x04000658 RID: 1624
		k_EInputActionOrigin_Switch_Reserved19,
		// Token: 0x04000659 RID: 1625
		k_EInputActionOrigin_Switch_Reserved20,
		// Token: 0x0400065A RID: 1626
		k_EInputActionOrigin_Count,
		// Token: 0x0400065B RID: 1627
		k_EInputActionOrigin_MaximumPossibleValue = 32767
	}
}
