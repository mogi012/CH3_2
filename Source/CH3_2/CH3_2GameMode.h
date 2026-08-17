// Copyright Epic Games, Inc. All Rights Reserved.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "CH3_2GameMode.generated.h"

/**
 *  Simple GameMode for a third person game
 */
UCLASS(Displayname = "MyPawnGamemode")
class ACH3_2GameMode : public AGameModeBase
{
	GENERATED_BODY()

public:
	
	/** Constructor */
	ACH3_2GameMode();
};



